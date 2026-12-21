const {useState,useEffect}=React

function Overview({d,en}){
 const all=d.entries,n=all.length
 const totals=[0,1,2].map(k=>all.filter(x=>x.profile.Level===k).length)
 return <section className="dash overview"><div className="label">WORDLENS　/　LEARNING</div>
 <h2>{en?'Learning overview':'学习概览'}</h2>
 <div className="kpis">{(en?['Saved','Lookups','Mastered','With notes']:['收藏总数','累计查询','掌握率','已有笔记']).map((k,i)=><div key={i}>{k}<strong>{[n,all.reduce((a,x)=>a+x.profile.Count,0),n?Math.round(totals[2]*100/n)+'%':'—',all.filter(x=>x.Note?.trim()).length][i]}</strong></div>)}</div>
 <section className="chartbox"><h3>{en?'Mastery by category':'各类掌握情况'}</h3>
 <div className="levels">{totals.map((x,i)=><span key={i}><i className={'dot l'+i}/> {(en?['Learning','Familiar','Mastered']:['初识','熟悉','掌握'])[i]}　{x}</span>)}</div>
 {['word','phrase','sentence'].map((kind,i)=>{
 const group=all.filter(x=>x.kind===kind)
 return <div key={kind}><div className="tools"><b>{(en?['Words','Phrases','Sentences']:['单词','短语','句子'])[i]}</b>{group.length}</div>
 <div className="dist">{totals.map((_,j)=>{let c=group.filter(x=>x.profile.Level===j).length;return c?<span key={j} className={'l'+j} style={{flex:c}} title={String(c)}>{c}</span>:null})}</div></div>
 })}
 </section><p>{en?'Based on current favorites and manually assigned levels.':'仅统计当前收藏，掌握程度按手动标记计算。'}</p></section>
}


export { Overview };
