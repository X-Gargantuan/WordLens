const {useState,useEffect}=React
import { send,Icon } from "./Shared.jsx"
function copiedSense(scene,definition){
 const words=s=>s.toLowerCase().match(/[a-z]+/g)?.join(' ')||''
 const gloss=words(definition),source=words(scene.Text),target=words(scene.Word)
 return !!gloss&&(gloss===target||(gloss.split(' ').length>=4&&(' '+source+' ').includes(' '+gloss+' ')))
}
function Reading({title,value:source,status,index,scene,en:immersive,kind,uiEnglish}){
 const [value,extra='']=source.replace(/^@lemma:.*$/gm,'').trim().replace(/^@(word|phrase|sentence)\r?\n/,'').split(/\r?\n@related\r?\n/)
 const related=extra.split(/\r?\n/).map(r=>r.split('|').map(t=>t.trim())).filter(r=>r.length===2)
 const sentence=kind==='sentence'
 const [cn,set]=useState(false)
 const [en,zh]=value.split('|||').map(x=>x.trim())
 const lines=en.split(/\n+/)
 const phon=zh&&lines.length>=2&&/^[/［\[（]/.test(en)?lines.shift():null
 const example=zh&&lines.length>1?lines.pop():null
 const rows=value.split(/\r?\n/).map(l=>l.split('|').map(t=>t.trim())).filter(a=>a.length===4&&a[0]&&a[1]&&a[2])

 const tag=rows.length>0&&value.split(/\r?\n/).map(t=>t.trim()).find(t=>/^@context(?:[:：]|$)/i.test(t))
 const [phrase='',contextZh,contextEn]=(tag||'').slice(9).split('|').map(t=>t.trim())
 const copied=scene&&!cn&&copiedSense(scene,scene.sense?.en||contextEn||'')
 const groups=new Map()
 for(const [pos,z] of rows){
  if(!groups.has(pos)) groups.set(pos,new Set())
  groups.get(pos).add(z.split(/[。！？\n]/)[0])
 }
 const oldGloss=zh?.split(/[。！？\n]/)[0]
 const dual=rows.length>0||zh
 const ipa=rows.length?value.match(/^\/[^/\n]+\//)?.[0]:phon
 const panel=React.useRef()
 useEffect(()=>{panel.current.scrollTop=0},[cn,title])
 return <article ref={panel} onMouseUp={()=>setTimeout(lookup,10)}>
 <div className={sentence?"head sentence":"head"}><h1 className={title.length>25?'long':''}>{title}</h1>{value&&<Voices title={title} value={value} index={index} en={uiEnglish}/>}</div>
 {!sentence&&ipa&&<div className="phon">{ipa}</div>}
 {!sentence&&!immersive&&dual&&<div className="tabs">{['English','中文简明'].map((t,i)=><button key={t} aria-pressed={cn===!!i} onClick={()=>set(!!i)}>{t}</button>)}</div>}

 {!sentence&&(scene||tag)&&<section className="scene">
 {scene&&<div>{scene.Text.slice(0,scene.Start)}<mark>{scene.Word}</mark>{scene.Text.slice(scene.Start+scene.Word.length)}</div>}
 {copied?<div className="sense"><small>{uiEnglish?"Context unavailable · see definitions below":"语境义未生成，请参考下方词典释义"}</small></div>:tag&&<div className="sense"><small>{cn?'语境义':'IN CONTEXT'}</small> {phrase&&<b>{phrase}</b>} {cn?(contextZh||rows[0][1]):(contextEn||rows[0][2])}</div>}
 </section>}
 {sentence&&!rows.length?<p className="translation">{status||value}</p>:rows.length>0?(cn?<div className="glosses">{[...groups].map(([pos,words])=><div key={pos} className="gloss"><b>{pos}</b><span>{[...words].join('；')}</span></div>)}</div>:
 <ol>{rows.map(([pos,z,def,ex],i)=><li key={i}><b>{pos}</b>{def}{ex&&<div className="example">{ex}</div>}</li>)}</ol>):
 <><p>{status||(!sentence&&immersive&&/[一-龥]/.test(en)?'Select this word again for an English explanation.':cn?oldGloss:lines.join('\n'))}</p>
 {!cn&&example&&<blockquote>{example}</blockquote>}</>}
 {related.length>0&&<section className="related">
 <div className="label">{immersive?'RELATED EXPRESSIONS':sentence?'相似句式与表达':'近似表达'}</div>
 {related.map(([exp,meaning],i)=><div className="alternative" key={i}><span>{exp}</span>{!immersive&&<small>{meaning}</small>}</div>)}
 </section>}
 </article>
}
let worker,player,playing
function british(text,test=false){
 return new Promise((resolve,reject)=>{
  if(!worker)worker=new Worker('rp.js')
  if(!test){player=player||new AudioContext();player.resume();if(playing)playing.stop()}
  worker.onerror=e=>{worker=null;reject(Error(e.message))}
  worker.onmessage=async e=>{
   try{
    if(!e.data||e.data.byteLength<500)throw Error("No audio")
    const ctx=test?new OfflineAudioContext(1,44100,44100):player
    const buffer=await ctx.decodeAudioData(e.data)
    if(!test){playing=ctx.createBufferSource();playing.buffer=buffer;playing.connect(ctx.destination);playing.start()}
    resolve(buffer.duration)
   }catch(err){reject(err)}
  }
  worker.postMessage(text)
 })
}
window.voiceTest=()=>british('water',true)
function Voices({title,value,index,en}){
 const text=/[一-龥]/.test(title)?value:title
 const [error,setError]=useState(false)
 return <div className="accents">
 <button title="British English" onClick={()=>british(text).catch(()=>setError(true))}><Icon name="sound"/>{en?'UK':'英'}</button>
 <button title="American English" onClick={()=>{if(playing)playing.stop();send('speak',{index})}}><Icon name="sound"/>{en?'US':'美'}</button>
 {error&&<small>Audio unavailable</small>}</div>
}
function selectionContext(selection,word){
 const range=selection.getRangeAt(0)
 const start=range.startContainer
 // Definitions and examples share a list item. Never include its part of speech or adjacent examples.
 const source=start.parentElement?.closest('.scene > div:first-child:not(.sense)')
 const node=source||start
 if(!node.contains(range.endContainer)||(!source&&node.nodeType!==Node.TEXT_NODE))return {}
 if(!node.parentElement?.closest('h1,li,.scene,blockquote,p,.alternative'))return {}
 const prefix=range.cloneRange()
 prefix.selectNodeContents(node)
 prefix.setEnd(start,range.startOffset)
 const raw=range.toString(),offset=prefix.toString().length+raw.length-raw.trimStart().length
 const text=node.textContent
 if(word.length>=300||text.slice(offset,offset+word.length)!==word)return {}
 const span=new Intl.Segmenter('en',{granularity:'sentence'}).segment(text).containing(offset)
 if(!span||offset+word.length>span.index+span.segment.length)return {}
 const left=Math.max(span.index,Math.min(offset-Math.floor((300-word.length)/2),span.index+span.segment.length-300))
 const part=text.slice(left,Math.min(left+300,span.index+span.segment.length))
 const context=part.trim()
 if(context===word||!/[a-z]/i.test(context.replace(word,'')))return {}
 return {context,start:offset-left-(part.length-part.trimStart().length)}
}
function lookup(){
 const selection=getSelection(),word=selection.toString().trim()
 if(!word||!selection.rangeCount||!selection.anchorNode?.parentElement?.closest('article'))return
 const scene=selectionContext(selection,word)
 selection.removeAllRanges()
 send('lookup',{word,selection:true,...scene})
}

window.lookup=lookup;
export { Reading };

