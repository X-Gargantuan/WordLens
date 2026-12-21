const {useState,useEffect}=React
import { send,Brand,Icon } from "./Shared.jsx"
import { Card } from "./Popup.jsx"
import { Overview } from "./Overview.jsx"
import { Library } from "./Library.jsx"
import { Settings } from "./Settings.jsx"
function App({d}){const en=d.opt.EnglishUI;document.documentElement.style.setProperty("--size",d.opt.Font+"px")
 useEffect(()=>{document.onkeydown=e=>{if(d.page==='card'){if(e.key==='Escape')send('close')}else if(e.key==='F11'||(e.key==='Escape'&&d.full)){e.preventDefault();send('full')}}},[d])
 if(d.page==='card')return <Card d={d}/>
 return <div className="shell"><header><Brand/><button className="state" onClick={()=>send('pause')} title="Toggle">{en?(d.enabled?'● Active':'○ Paused'):d.enabled?'●　划词开启':'○　划词暂停'}</button>
 <button onClick={()=>send(d.page==='overview'?'library':'overview')}>{d.page==='overview'?(en?'Library':'我的收藏'):(en?'Learning':'学习概览')}</button>
 <button onClick={()=>send(d.page!=='settings'?'settings':'library')}><Icon name={d.page!=='settings'?'settings':'book'}/>{en?(d.page!=='settings'?'Settings':'Library'):d.page!=='settings'?'设置':'返回收藏'}</button>
 <button title="F11" onClick={()=>send('full')}><Icon name="full"/></button></header>
 {d.page==='library'?<Library d={d}/>:d.page==="overview"?<Overview d={d} en={en}/>:<Settings d={d}/>}</div>
}
const root=ReactDOM.createRoot(document.getElementById('app'))
chrome.webview.addEventListener('message',e=>root.render(<App d={e.data}/>))
send('ready')
