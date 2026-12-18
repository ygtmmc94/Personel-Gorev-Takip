import hashlib, hmac, os, sys, json, secrets, sqlite3, time, threading, ssl, socket, subprocess, re, ipaddress, fcntl
from datetime import datetime, date, timedelta
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path

HOME = Path(sys.argv[1])
ROOT = Path(__file__).parent
os.umask(0o077)
HOME.mkdir(exist_ok=True, parents=True)
lockfile = open(HOME/'team.lock','w')
fcntl.flock(lockfile, fcntl.LOCK_EX|fcntl.LOCK_NB)
secret = sys.stdin.readline().strip()
sql = sqlite3.connect(HOME/'ekip.sqlite', check_same_thread=False)
sql.executescript("""
CREATE TABLE IF NOT EXISTS board(rev INTEGER PRIMARY KEY, data TEXT);
CREATE TABLE IF NOT EXISTS accounts(uid INTEGER PRIMARY KEY, login TEXT UNIQUE, salt TEXT, digest TEXT, expires REAL);
CREATE TABLE IF NOT EXISTS notices(id INTEGER PRIMARY KEY, uid INTEGER, message TEXT, task INTEGER, stamp TEXT, seen INTEGER DEFAULT 0, dedup TEXT UNIQUE);
""")
mutex = threading.Lock()
sessions, failures = {}, {}
sharing = {}
lan = None
def one(query,*args):
    return sql.execute(query,args).fetchone()

def require(cond, msg='Bu işlem için yetkin yok.'):
    if not cond: raise ValueError(msg)

def password(pw,salt):
    require(isinstance(pw,str) and len(pw)<=256,'Parola en fazla 256 karakter olabilir.')
    return hashlib.pbkdf2_hmac('sha256',pw.encode(),bytes.fromhex(salt),600000).hex()

def setpass(uid,login,pw,invite=False):
    require(re.fullmatch('[a-z0-9._-]{3,40}',login),'Kullanıcı adı 3–40 karakter olmalı. İngilizce harf, rakam, nokta, tire veya alt çizgi kullan.')
    require(len(pw)>=12 and pw.strip(),'En az 12 karakterli bir parola seç.')
    require(not one('select 1 from accounts where login=? and uid!=?',login,uid),'Bu kullanıcı adı kullanımda.')
    salt=secrets.token_hex(16)
    sql.execute('insert or replace into accounts values(?,?,?,?,?)',(uid,login,salt,password(pw,salt),time.time()+86400 if invite else 0))
    for key,v in list(sessions.items()):
        if v[0]==uid: sessions.pop(key)

def notify(uid,msg,task=None,key=None):
    sql.execute('insert or ignore into notices(uid,message,task,stamp,dedup) values (?,?,?,?,?)',(uid,msg,task,datetime.now().strftime('%d.%m.%Y %H:%M'),key))

def validate(db):
    users=db['users']
    require(users[0]['admin'] is True)
    for u in users:
        if u is not None: require(type(u['admin']) is bool and isinstance(u['name'],str) and u['name'].strip())
    def valid(x):
        return type(x) is int and 0<=x<9007199254740991
    ids=set()
    for s in db['sprints']:
        require(valid(s['id']) and s['id'] and s['id'] not in ids and s['name'].strip())
        require(date.fromisoformat(s['start'])<=date.fromisoformat(s['end']),'Sprint tarihlerini kontrol et.')
        ids.add(s['id'])
    require(sum(s['status']=='active' for s in db['sprints'])<=1,'Önce aktif sprinti kapat.')
    keys=set()
    for t in db['tasks']:
        require(valid(t['id']) and t['id'] not in keys and t['id']<db['next'])
        keys.add(t['id'])
        require(valid(t['owner']) and users[t['owner']] and t['state'] in range(4) and t['type'] in range(3) and t['priority'] in range(3))
        require(date.fromisoformat(t['start'])<=date.fromisoformat(t['end']),'Görev tarihlerini kontrol et.')
        require(t['topic'].strip() and isinstance(t['logs'],list))
        require(valid(t.get('sprint',0)) and (not t.get('sprint') or t['sprint'] in ids))

def update(old,new,uid):
    validate(new)
    users=old['users']
    admin=users[uid]['admin']
    before={t['id']:t for t in old['tasks']}
    if not admin:
        require({**new,'tasks':[]}=={**old,'tasks':[]} and list(before)==[t['id'] for t in new['tasks']])
    for i, in sql.execute('select uid from accounts'):
        require(new['users'][i])
    today=date.today().isoformat()
    for t in new['tasks']:
        prev=before.get(t['id'],{})
        if t==prev: continue
        if not admin:
            require(prev.get('owner')==uid and not prev.get('archived') and prev['state']!=3 and t['state']!=3)
            require({**prev,'logs':t['logs'],'state':t['state'],'demo':False}==t)
            require(t['logs'][1:]==prev['logs'] and len(t['logs'])==len(prev['logs'])+1)
            t['logs'][0]={'by':users[uid]['name'],'when':datetime.now().strftime('%d.%m.%Y %H:%M'),'msg':['Yapılacak','Devam ediyor','İncelemede'][t['state']],'note':str(t['logs'][0]['note'])}
        if t['state']!=3: t.pop('done',None)
        elif prev.get('state')!=3 and not t.get('oldId'): t['done']=today
        elif prev.get('state')!=3 and prev: t['done']=today
        elif prev.get('done'): t['done']=prev['done']
        action='Görev atandı' if prev.get('owner')!=t['owner'] else ('Tamamlandı' if t['state']==3 else 'Güncellendi')
        targets={t['owner']}|{i for i,u in enumerate(new['users']) if u and u['admin']}
        if prev: targets.add(prev['owner'])
        for i in targets-{uid}:
            notify(i,f"{action} · PG-{t['id']} · {t['topic']}",t['id'])
    if old['sprints']!=new['sprints']:
        for s in new['sprints']:
            if s not in old['sprints']:
                for i,u in enumerate(new['users']):
                    if u and i!=uid: notify(i,'Sprint güncellendi · '+s['name'])
    sql.execute('update board set rev=rev+1,data=?',(json.dumps(new),))

def issue(uid):
    key=secrets.token_urlsafe(32)
    sessions[key]=(uid,time.time()+43200)
    return {'token':key}

def api(a,p,token,local,ip):
    row=one('select * from board')
    if a=='status': return {'setup':not row}
    login=p.get('login','').strip().lower()
    pw=p.get('pw','')
    if a=='setup':
        require(local and not row)
        src=HOME/'pano.json'
        db=json.loads(src.read_text()) if src.exists() else {'tasks':[],'users':[{'name':'Yiğit','admin':True}],'next':1}
        db['sprints']=[]
        db['users'][0]['admin']=True
        validate(db)
        setpass(0,login,pw)
        sql.execute('insert into board values(1,?)',(json.dumps(db),))
        return issue(0)
    if a=='login':
        now=time.time()
        failures[ip]=[x for x in failures.get(ip,[]) if now-x<120]
        require(len(failures[ip])<10,'Çok fazla deneme. İki dakika bekle.')
        failures[ip].append(now)
        account=one('select uid,salt,digest,expires from accounts where login=?',login)
        digest=password(pw,account[1] if account else '00'*16)
        require(account and hmac.compare_digest(digest,account[2]),'Kullanıcı adı veya parola hatalı.')
        uid,_,_,expiry=account
        if expiry:
            require(expiry>now,'Davet süresi doldu. Yeni kod iste.')
            if not p.get('newpw'): return {'activate':True}
            require(p['newpw']!=pw,'Koddan farklı bir parola seç.')
            setpass(uid,login,p['newpw'])
        failures[ip]=[]
        return issue(uid)
    uid,expiry=sessions.get(token,(None,0))
    require(expiry>time.time(),'Oturum kapandı.')
    rev,raw=row
    db=json.loads(raw)
    admin=db['users'][uid]['admin']
    if a=='logout':
        sessions.pop(token,None)
        return {}
    if a=='password':
        login,salt,digest=one('select login,salt,digest from accounts where uid=?',uid)
        require(hmac.compare_digest(password(pw,salt),digest),'Mevcut parola yanlış.')
        setpass(uid,login,p['newpw'])
        return issue(uid)
    if a=='invite':
        i=p['uid']
        require(admin and i>0 and i!=uid and db['users'][i] and (uid==0 or not db['users'][i]['admin']))
        code=secrets.token_urlsafe(15)
        setpass(i,login,code,True)
        db['users'][i]['demo']=False
        sql.execute('update board set rev=rev+1,data=?',(json.dumps(db),))
        return {'code':code}
    if a=='share':
        require(local and uid==0)
        network(p['enabled'])
        return sharing
    if a=='write':
        require(rev==p['rev'],'Pano değişti. Yeniden yükleyip tekrar dene.')
        update(db,p['db'],uid)
        rev+=1
        db=p['db']
    elif a=='read':
        sql.execute('update notices set seen=1 where uid=? and id<=?',(uid,p['id']))
    else: require(a=='sync')
    today=date.today()
    for t in db['tasks']:
        if t['owner']==uid and not t.get('archived') and t['state']!=3 and not t.get('demo'):
            left=(date.fromisoformat(t['end'])-today).days
            if left<=1:
                label='Gecikti' if left<0 else ('Bugün bitiyor' if not left else 'Yarın bitiyor')
                notify(uid,label+' · '+t['topic'],t['id'],str((uid,t['id'],t['end'],label)))
    notes=sql.execute('select id,message,task,stamp,seen from notices where uid=? order by id desc limit 150',(uid,)).fetchall()
    accounts={i:[n,bool(e)] for i,n,e in sql.execute('select uid,login,expires from accounts') if admin or i==uid}
    return dict(rev=rev,db=db if p.get('since')!=rev else None,uid=uid,notes=notes,accounts=accounts,network=sharing if local and uid==0 else None)


class Server(ThreadingHTTPServer):
    daemon_threads=True
    def get_request(self):
        client,addr=super().get_request()
        client.settimeout(8)
        return client,addr
    def finish_request(self,client,addr):
        if hasattr(self,'context'):
            try:
                with self.context.wrap_socket(client,server_side=True) as tls:
                    super().finish_request(tls,addr)
            except OSError: pass
        else: super().finish_request(client,addr)

def network(enable):
    global lan,sharing
    if lan:
        lan.shutdown()
        lan.server_close()
        lan=None
    sharing={}
    if not enable:return
    if len(sys.argv)>2 and sys.argv[2]=='test':
        host='127.0.0.1'
    else:
        output=subprocess.check_output(['/sbin/ifconfig']).decode()
        hosts=re.findall(r'inet ([\d.]+) netmask',output)
        host=next((ip for ip in hosts if ip.startswith(('192.168.','10.')) or re.match(r'172\.(1[6-9]|2\d|3[01])\.',ip)),None)
        require(host,'Yerel ağ bulunamadı. Wi-Fi bağlantını kontrol et.')
    cert=HOME/(host+'.pem')
    key=HOME/(host+'.key')
    config=HOME/'cert.cnf'
    config.write_text('[req]\ndistinguished_name=dn\nprompt=no\nx509_extensions=ext\n[dn]\nCN='+host+'\n[ext]\nsubjectAltName=IP:'+host+'\nbasicConstraints=critical,CA:FALSE\nextendedKeyUsage=serverAuth\n')
    if not key.exists() or not cert.exists() or time.time()-cert.stat().st_mtime>300*86400:
        subprocess.run(['/usr/bin/openssl','req','-new','-x509','-newkey','rsa:3072','-nodes','-days','360','-config',str(config),'-keyout',str(key),'-out',str(cert)],check=True,stderr=subprocess.DEVNULL)
    context=ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
    context.minimum_version=ssl.TLSVersion.TLSv1_2
    context.load_cert_chain(cert,key)
    lan=Server((host,0 if host=='127.0.0.1' else 8743),Handler)
    lan.context=context
    fingerprint=hashlib.sha256(ssl.PEM_cert_to_DER_cert(cert.read_text())).hexdigest()
    sharing={'url':'https://%s:%d'%lan.server_address,'fingerprint':fingerprint}
    threading.Thread(target=lan.serve_forever,daemon=True).start()

class Handler(BaseHTTPRequestHandler):
    def log_message(self,*args): pass
    def reply(self,data,kind='application/json',status=200):
        self.send_response(status)
        self.send_header('Content-Type',kind+'; charset=utf-8')
        self.send_header('Cache-Control','no-store')
        self.send_header('X-Content-Type-Options','nosniff')
        self.send_header('Content-Security-Policy',"frame-ancestors 'none'; base-uri 'none'; form-action 'none'")
        self.end_headers()
        self.wfile.write(data)
    def do_GET(self):
        if self.path!='/': return self.send_error(404)
        self.reply((ROOT/'index.html').read_bytes(),'text/html')
    def do_POST(self):
        try:
            secure=hasattr(self.server,'context')
            host='%s:%d'%self.server.server_address
            require(self.headers.get('Host')==host and self.headers.get('Origin')==('https://' if secure else 'http://')+host)
            require(self.headers.get('Content-Type')=='application/json')
            size=int(self.headers['Content-Length'])
            require(0<size<=16000000,'Kayıt boyutu sınırı aşıldı.')
            payload=json.loads(self.rfile.read(size))
            local=not secure and secret and hmac.compare_digest(secret,self.headers.get('X-Desktop',''))
            with mutex,sql:
                result=api(self.path[1:],payload,self.headers.get('Authorization',''),local,self.client_address[0])
            self.reply(json.dumps(result).encode())
        except Exception as err:
            msg=str(err) if type(err)==ValueError else 'İşlem başarısız. Bilgileri ve bağlantıyı kontrol et.'
            self.reply(json.dumps({'error':msg}).encode(),status=400)

if __name__=='__main__':
    server=Server(('127.0.0.1',0),Handler)
    print(server.server_port,flush=True)
    def watch():
        sys.stdin.read()
        os._exit(0)
    threading.Thread(target=watch,daemon=True).start()
    server.serve_forever()

