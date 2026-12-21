const {useState,useEffect}=React
import { send,Icon,Brand } from "./Shared.jsx"
import { KindSelect } from "./Editor.jsx"
import { Reading } from "./Reading.jsx"
function Card({d}){
 const en=d.opt.EnglishUI
 const drag=React.useRef()
 return <section className="popup"><header onPointerDown={e=>{if(e.target.closest('button'))return;drag.current=[e.screenX,e.screenY];e.currentTarget.setPointerCapture(e.pointerId)}} onPointerUp={e=>{if(!drag.current)return;send('move',{dx:e.screenX-drag.current[0],dy:e.screenY-drag.current[1]});drag.current=null}}>
 {d.back?<button onClick={()=>send('back')}>← {en?'Back':'返回'}</button>:<Brand/>}
 {d.answer&&<KindSelect value={d.kind} en={en} onChange={kind=>send("classify",{kind})}/>}
 <button className="pin" aria-pressed={d.opt.Pin} onClick={()=>send('pin')}>{d.opt.Pin?(en?'Pinned':'已固定'):(en?'Pin':'固定')}</button>
 <button title="Close" onClick={()=>send('close')}><Icon name="close"/></button></header>
 <Reading key={d.title+d.answer+en} title={d.title} status={en&&d.status?(d.status.includes('正在')?'Looking up…':'Unable to translate. Check selection, limit and settings.'):d.status} value={d.answer} kind={d.kind} scene={d.scene} en={d.opt.Immerse} uiEnglish={en}/>
 <footer><button onClick={()=>send('library')}><Icon name="book"/>{en?'Library':'我的收藏'} {d.answer&&d.count>0?'· '+d.count:''}</button><button className="primary" disabled={!d.answer||d.saved||d.saving} onClick={()=>send('save',{term:d.title})}><Icon name="save"/>{d.saving?'…':d.saved?(en?'Saved':'已收藏'):(en?'Save':'收藏')}</button></footer></section>
}

export { Card };

