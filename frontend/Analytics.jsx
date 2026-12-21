const {useState,useEffect}=React

function Slider({name,label,min,max,initial,unit}){
 const [n,set]=useState(initial)
 return <label className="slider">
  <span>{label}<output>{n} {unit}</output></span>
  <input type="range" name={name} min={min} max={max} value={n} aria-label={label}
   aria-valuetext={n+' '+unit} onChange={e=>set(e.target.valueAsNumber)}
   style={{'--pct':((n-min)*100/(max-min))+'%'}}/>
 </label>
}
const fmt=n=>Number(n).toLocaleString('en-US',{maximumFractionDigits:1})
const dateKey=d=>[d.getFullYear(),String(d.getMonth()+1).padStart(2,'0'),String(d.getDate()).padStart(2,'0')].join('-')
function Dashboard({u,en,close}){
 const tr=(a,b)=>en?b:a
 const [range,setRange]=useState(7),[selected,select]=useState(null)
 const [end,shift]=useState(()=>dateKey(new Date()))
 const days=Array.from({length:range},(_,i)=>{
  const d=new Date(end+'T12:00:00');d.setDate(d.getDate()+i-range+1)
  const date=dateKey(d)
  return {date,Input:0,Output:0,Calls:0,Total:0,Queries:0,QueryTokens:0,Hits:0,...u.Days?.[date]}
 })
 const sum=k=>days.reduce((n,d)=>n+d[k],0)
 const total=sum('Total'),queries=sum('Queries'),qt=sum('QueryTokens'),input=sum('Input')
 const max=Math.max(...days.map(d=>d.Total),1)
 const pick=days.find(d=>d.date===selected)||days[days.length-1]
 const avg=(n,d)=>d?fmt(n/d):'—'
 const values=[[tr('区间用量','Period tokens'),fmt(total)],[tr('平均 Token / 次','Tokens / lookup'),avg(qt,queries)],[tr('查询次数','Lookups'),fmt(queries)],[tr('缓存命中','Cache hits'),fmt(sum('Hits'))]]
 const legacy=u.Total-Object.values(u.Days||{}).reduce((v,d)=>v+d.Total,0)
 return <section className="dash">
 <button className="return" onClick={close}>← {tr('返回设置','Settings')}</button>
 <div className="dashhead"><h2>{tr('Token 用量','Token usage')}</h2>
 <div className="period">{[7,30].map(n=><button key={n} aria-pressed={range===n} onClick={()=>{setRange(n);select(null)}}>{n}{tr(' 天',' days')}</button>)}<input aria-label="End date" type="date" value={end} max={dateKey(new Date())} onChange={e=>{if(e.target.value&&e.target.validity.valid){shift(e.target.value);select(null)}}}/></div></div>
 <div className="kpis">{values.map(([k,v])=><div key={k}>{k}<strong>{v}</strong></div>)}</div>
 <div className="chartbox">
 <div className="legend"><b>{tr('每日消耗','Daily tokens')}</b><span>{tr('输入','Input')} {fmt(input)}</span><span>{tr('输出','Output')} {fmt(sum('Output'))}</span></div>
 <div className="plot">{days.map((d,i)=><button key={d.date} title={d.date+' · '+fmt(d.Total)+' tokens'} aria-pressed={pick.date===d.date} onClick={()=>select(d.date)} onFocus={()=>select(d.date)} onMouseEnter={()=>select(d.date)}>
 {range===7&&<small>{fmt(d.Total)}</small>}
 <span style={{height:(d.Total/max*80)+'%'}}><em style={{height:(d.Total?100*d.Output/d.Total:0)+'%'}}/></span>
 <time>{range===7||i%5===0||i===29?d.date.slice(5).replace('-','/'):''}</time></button>)}</div>
 <div className="selection"><b>{pick.date}</b><span>{fmt(pick.Total)} tokens</span><span>{tr('输入','In')} {fmt(pick.Input)}</span><span>{tr('输出','Out')} {fmt(pick.Output)}</span><span>API × {fmt(pick.Calls)}</span></div>
 </div>
 <div className="breakdown"><div><b>{tr('区间用途','By activity')}</b>
 {[[tr('划词与递归查询','Lookups'),qt],[tr('收藏与补全','Dictionary entries'),total-qt],[tr('API 请求','API calls'),sum('Calls')]].map(([k,n])=><div key={k}>{k}<b>{fmt(n)}</b></div>)}</div>
 <div><b>{tr('历史累计','All time')}</b>
 {[[tr('总 Token','Total tokens'),u.Total],[tr('输入 / 输出','Input / output'),fmt(u.Input)+' / '+fmt(u.Output)],['API',u.Calls]].map(([k,n])=><div key={k}>{k}<b>{typeof n==='string'?n:fmt(n)}</b></div>)}</div></div>
 <p>{tr('按本机日期统计。每次查询均值包含缓存命中（0 Token），不含收藏与补全。','Local dates. Average includes cache hits at zero cost and excludes dictionary requests.')} {legacy>0&&tr('升级前的 '+fmt(legacy)+' Token 仅计入历史累计。',fmt(legacy)+' earlier tokens are only included in all-time totals.')}</p>
 </section>
}


export { Slider,Dashboard,fmt };
