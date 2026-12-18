"""Run with python3 integration.py. Uses an isolated directory and loopback only."""
import hashlib, http.client, ssl, json, secrets, subprocess, tempfile, sys
from pathlib import Path

with tempfile.TemporaryDirectory() as tmp:
    key=secrets.token_hex(32)
    server=subprocess.Popen([sys.executable,'-I','-B',str(Path(__file__).with_name('server.py')),tmp,'test'],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True)
    try:
        server.stdin.write(key+'\n')
        server.stdin.flush()
        addr='127.0.0.1:'+server.stdout.readline().strip()
        def call(action,data={},token='',remote=False,ok=True):
            if remote:
                host=sharing['url'][8:]
                ctx=ssl.create_default_context(cafile=tmp+'/127.0.0.1.pem')
                conn=http.client.HTTPSConnection(host,context=ctx,timeout=8)
                conn.connect()
                assert hashlib.sha256(conn.sock.getpeercert(True)).hexdigest()==sharing['fingerprint']
            else:
                host=addr
                conn=http.client.HTTPConnection(host,timeout=8)
            conn.request('POST','/'+action,json.dumps(data),{'Content-Type':'application/json','Origin':('https://' if remote else 'http://')+host,'Authorization':token,'X-Desktop':'' if remote else key})
            r=conn.getresponse()
            result=json.loads(r.read())
            conn.close()
            assert (r.status==200)==ok,(action,result)
            return result
        pw=secrets.token_urlsafe()
        auth={'login':'admin','pw':pw}
        admin=call('setup',auth)['token']
        sharing=call('share',{'enabled':True},admin)
        call('sync',remote=True,ok=False)
        info=call('sync',token=admin)
        info['db']['users'].append({'name':'Ece','admin':False})
        call('write',info,admin)
        code=call('invite',{'login':'ece','uid':1},admin)['code']
        login={'login':'ece','pw':code}
        assert call('login',login,remote=True)['activate']
        newpw=secrets.token_urlsafe()
        member=call('login',dict(login,newpw=newpw),remote=True)['token']
        call('login',login,remote=True,ok=False)
        call('share',{'enabled':False},member,True,False)
        snapshot=call('sync',token=member,remote=True)
        assert snapshot['db']['users'][1]['name']=='Ece'
        info=call('sync',token=admin)
        info['db']['sprints']=[dict(id=1,name='Sprint',start='2026-01-01',end='2026-01-02',status='active')]
        call('write',info,admin)
        call('write',snapshot,member,True,False)
        result=call('sync',token=member,remote=True)
        assert result['notes'] and result['db']['sprints'][0]['name']=='Sprint'
        call('logout',token=member,remote=True)
        call('sync',token=member,remote=True,ok=False)
        call('share',{'enabled':False},admin)
        print('HTTPS, accounts, shared board, conflict, notifications and logout OK')
    finally:
        server.stdin.close()
        server.wait(timeout=5)

