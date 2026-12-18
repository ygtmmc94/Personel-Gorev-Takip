try {
await started
const check=(x,s)=>{if(!x)throw Error(s+' '+$('toast').textContent+' '+$('offline').textContent)}
const pause=()=>new Promise(r=>setTimeout(r,70))
const submit=async()=>{document.querySelector('dialog form').requestSubmit();while(busy)await pause()}
const input=(name,value)=>document.querySelector('dialog [name='+name+']').value=value
const pw=crypto.randomUUID()
check($('signin'),'login')
token=(await api('setup',{login:'testuser',pw})).token
await refresh(true)
check(db && network,'initial')
go(2);person();input('name','Test kişi');await submit()
let i=db.users.length-1
let code=(await api('invite',{login:'test2',uid:i})).code
consume(await api('sync'))
go(4);sprintEdit();input('name','İlk sprint');input('status','active');await submit()
check(db.sprints.length,'sprints')
sp=1;go(0);edit();input('topic','Ekip testi');input('owner',i);await submit()
let id=db.next-1
check(find(id)?.sprint===1,'task')
let root=token
let member=(await api('login',{login:'test2',pw:code,newpw:crypto.randomUUID()})).token
token=member;consume(await api('sync'));go(6);check(notes.length,'notification')
await markRead();check(notes.every(n=>n[4]),'read')
let fake=JSON.parse(JSON.stringify(db));fake.users[i].admin=true
let denied=false
try{await api('write',{rev,db:fake})}catch{denied=true}
check(denied,'permission')
go(0);edit(id);input('state',2);input('note','Hazır');await submit()
check(find(id).state===2,'review')
token=root;consume(await api('sync'));move(id,3);while(busy)await pause()
check(find(id).done===day(),'done')
go(5);check($('content').innerText.includes('100%'),'report')
network=await api('share',{enabled:true})
check(network.url.startsWith('https'),'TLS')
network=await api('share',{enabled:false})
return 'ok'
}catch(e){return String(e)+' '+e.stack}
