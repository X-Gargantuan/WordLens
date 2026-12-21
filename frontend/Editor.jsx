const {useState,useEffect}=React
import { send } from "./Shared.jsx"
function Level({item,en}){
 const levels=en?['Learning','Familiar','Mastered']:['初识','熟悉','掌握']
 return <div className="levels">{levels.map((name,i)=><button key={i} aria-pressed={item.profile.Level===i} onClick={()=>send('level',{id:item.Key,level:i})}><i className={'dot l'+i}/>{name}</button>)}</div>
}
function KindSelect({value,en,onChange}){
 return <select aria-label={en?'Type':'分类'} value={value} onChange={e=>onChange(e.target.value)}>
 {['word','phrase','sentence'].map((k,i)=><option key={k} value={k}>{(en?['Word','Phrase','Sentence']:['单词','短语','句子'])[i]}</option>)}
 </select>
}
function Editor({item,en,close}){
 const [kind,set]=useState(item.kind)
 const [note,write]=useState(item.Note||'')
 const clean=item.Value.replace(/^@(sentence|word|phrase)\r?\n/,'')
 const [body,related='']=clean.split(/\r?\n@related\r?\n/)
 const [lines,update]=useState(body.split(/\r?\n/))
 const [similar,change]=useState(related)
 function submit(action){
  if(action==='regenerate'&&!confirm(en?'Replace the definition with a new DeepSeek response? This uses tokens.':'将另发一次 DeepSeek 请求，替换原释义。是否继续？'))return
  send(action,{id:item.Key,kind,note,value:lines.join('\n')+(similar.trim()?'\n@related\n'+similar.trim():'')});close()
 }
 return <div className="veil"><section className="editor">
 <div className="tools"><strong>{item.Term}</strong><KindSelect value={kind} en={en} onChange={set}/></div>
 <label>{en?'Personal notes':'个人笔记'}<textarea value={note} onChange={e=>write(e.target.value)}/></label>
 <p className="editHint">{en?"Save keeps your edits. Regenerate requests a new definition for the selected type.":"保存可保留手动编辑。若需要按新分类重写释义，请选「按分类重新生成」。"}</p><h3>{en?'Definition':'编辑释义'}</h3>
 {lines.map((line,i)=>{
  let cells=line.split('|');const split=cells.length===4
  if(!split)cells=[line]
  return <div className="lineEdit" key={i}>{cells.map((v,j)=><label key={j}>{split?(en?['Part of speech','Chinese','English','Example']:['词性','中文','英文','例句'])[j]:''}
  <textarea value={v} onChange={e=>{cells[j]=e.target.value.replace(/[|]/g,'｜');update(lines.map((t,l)=>i===l?cells.join('|'):t))}}/></label>)}</div>
 })}
 {(related||kind!=='word')&&<label>{en?'Related · English | Chinese':'近似表达 · 每行 英文 | 中文'}<textarea value={similar} onChange={e=>change(e.target.value)}/></label>}
 <div className="tools"><button onClick={close}>{en?'Cancel':'取消'}</button><button onClick={()=>submit('regenerate')}>{en?'Regenerate':'按分类重新生成'}</button><button className="primary" disabled={!lines.join('').trim()} onClick={()=>submit('edit')}>{en?'Save':'保存'}</button></div>
 </section></div>
}

export { Level,KindSelect,Editor };

