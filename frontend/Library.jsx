const {useState,useEffect}=React
import { send,Icon } from "./Shared.jsx"
import { Level,Editor } from "./Editor.jsx"
import { Reading } from "./Reading.jsx"
function Trash(){
 return <svg aria-hidden="true" width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round"><path d="M3 6h18M9 6V3h6v3M5 6l1 15h12l1-15M10 10v7m4-7v7"/></svg>
}
function DeleteDialog({item,en,cancel}){
 const ref=React.useRef(null)
 useEffect(()=>{ref.current.showModal()},[])
 return <dialog ref={ref} className="deleteDialog" aria-labelledby="deleteHeading" onCancel={cancel}>
 <h2 id="deleteHeading">{en?'Delete favorite?':'删除收藏？'}</h2>
 <strong>{item.Term}</strong>
 <p>{en?'This removes the definition, notes, mastery and lookup history. This cannot be undone.':'将同时清除释义、笔记、掌握状态和查询次数。删除后无法撤销。'}</p>
 <div><button className="keep" onClick={cancel}>{en?'Cancel':'取消'}</button>
 <button className="erase" disabled={item.saving} onClick={()=>{send('remove',{id:item.Key});cancel()}}>{en?'Delete':'确认删除'}</button></div>
 </dialog>
}
function Library({d}){
 const [q,search]=useState(''),[selected,choose]=useState(null),[confirm,ask]=useState(null)
 const en=d.opt.EnglishUI
 const [filter,level]=useState(-1),[term,type]=useState(''),[editing,edit]=useState(null)
 const types=['word','phrase','sentence']
 const [chosen,change]=useState(null)
 const category=chosen||types.find(t=>d.entries.some(x=>x.kind===t))||'word'
 const rows=d.entries.map((e,i)=>({...e,i})).filter(e=>e.kind===category&&(filter===-1||filter===e.profile.Level)&&e.Term.toLowerCase().includes(q.trim().toLowerCase())).sort((a,b)=>(d.opt.Sort==='count'?b.profile.Count-a.profile.Count:0)||b.profile.Time-a.profile.Time||a.i-b.i)
 const target=d.entries.find(x=>x.Key===confirm)
 const current=rows.find(e=>e.Key===selected)||rows[0]
 function select(item){choose(item.Key);ask(null)}
 return <main>
 <aside><div className="label">MY COLLECTION</div><h2>{en?'Library':'我的收藏'} <small>{d.entries.length}</small></h2>
 <div className="search direct"><input placeholder={en?'Look up anything':'主动查词 · 输入后回车'} value={term} onChange={e=>type(e.target.value)} onKeyDown={e=>{if(e.key==='Enter'&&!e.nativeEvent.isComposing&&term.trim())send('lookup',{word:term})}}/><button title="Enter" disabled={!term.trim()} onClick={()=>send('lookup',{word:term})}><Icon name="arrow"/></button></div>
 <div className="categories">{types.map((type,i)=><button key={type} data-kind={type} aria-pressed={category===type} onClick={()=>{change(type);choose(null);search('');ask(null)}}>{(en?['Words','Phrases','Sentences']:['单词','短语','句子'])[i]}<small>{d.entries.filter(e=>e.kind===type).length}</small></button>)}</div>
 <label className="search"><Icon name="search"/><input placeholder={en?'Search this category':'搜索当前分类'} value={q} onChange={e=>{search(e.target.value);ask(null)}}/>{q&&<button onClick={()=>search('')}><Icon name="close"/></button>}</label>
 <div className="filters">{[-1,0,1,2].map((v,i)=><button key={v} aria-pressed={filter===v} onClick={()=>{level(v);ask(null)}}>{v>=0&&<i className={'dot l'+v}/>}{(en?['All','New','Fair','Known']:['全部','初识','熟悉','掌握'])[i]}</button>)}</div>
 <div className="sort">{['recent','count'].map((k,i)=><button key={k} aria-pressed={d.opt.Sort===k} onClick={()=>send('sort',{order:k})}>{(en?['Recent','Lookups']:['收藏时间','查询次数'])[i]} ↓</button>)}</div>
 <nav>{rows.map(e=><div className="savedRow" key={e.Key}><button className="openEntry" aria-current={current.i===e.i} onClick={()=>select(e)}><i className={'dot l'+e.profile.Level}/><span title={e.Term}>{e.Term}</span><small>{e.profile.Count}</small></button><button className="trash" title={en?"Delete favorite":"删除收藏"} aria-label={(en?"Delete ":"删除收藏 ")+e.Term} disabled={e.saving} onClick={()=>ask(e.Key)}><Trash/></button></div>)}</nav></aside>
 <section className="page">{current?<><div className="folio"><span>{en?'LOOKUPS':'查询次数'}　{current.profile.Count}</span>
 {!current.Frozen&&<button disabled={current.saving} onClick={()=>send("freeze",{id:current.Key})}>{current.saving?'…':en?'Complete':'补全词典'}</button>}
 <span>{current.profile.Time>0?new Date(current.profile.Time).toLocaleString(en?'en-GB':'zh-CN',{dateStyle:'medium',timeStyle:'short'}):'—'}</span></div>
 <Reading key={current.Term+current.Value+en} title={current.Term} kind={current.kind} value={current.Value} index={current.i} en={d.opt.Immerse} uiEnglish={en}/>
 {current.Note&&<div className="memo">{current.Note}</div>}
 {editing&&<Editor key={editing.Key} item={editing} en={en} close={()=>edit(null)}/>}
 <div className="tools"><Level item={current} en={en}/>
 <button disabled={current.saving} onClick={()=>edit(current)}>{en?'Edit · Notes':'编辑 · 笔记'}</button>
 <button className="removeEntry" disabled={current.saving} onClick={()=>ask(current.Key)}><Trash/>{en?"Delete":"删除收藏"}</button></div>
 {target&&<DeleteDialog item={target} en={en} cancel={()=>ask(null)}/>}
 <footer><span>{rows.indexOf(current)+1}　/　{rows.length}</span>{[-1,1].map(step=><button key={step} disabled={!rows[rows.indexOf(current)+step]} onClick={()=>select(rows[rows.indexOf(current)+step])}>{step<0?(en?'Previous':'上一条'):(en?'Next':'下一条')}</button>)}</footer></>:<div className="empty"><em>W</em><h2>{q||filter>=0?(en?'No matches':'没有匹配的词条'):(en?'No entries yet':'此分类暂无收藏')}</h2><p>{en?'Select a word in Codex and choose Save.':'在 Codex 中拖选英文，点击翻译浮窗中的「收藏」。'}</p></div>}</section>
 </main>
}

export { Library };


