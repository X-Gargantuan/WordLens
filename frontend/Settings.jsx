const {useState,useEffect}=React
import { send } from "./Shared.jsx"
import { Slider,Dashboard,fmt } from "./Analytics.jsx"
function Settings({d}){
 const [open,show]=useState(false)
 const [scope,setScope]=useState(d.opt.Scope||'codex')
 const [allowed,setAllowed]=useState(d.opt.AllowedApps||'')
 const [blocked,setBlocked]=useState(d.opt.BlockedApps||'')
 const en=d.opt.EnglishUI, u=d.usage
 return <>{open&&<Dashboard u={u} en={en} close={()=>show(false)}/>}<form hidden={open} onSubmit={e=>{e.preventDefault();const f=e.target.elements;send('apply',{scope,allowedApps:allowed,blockedApps:blocked,extendedCopy:f.extendedCopy.checked,token:f.token.value,limit:+f.cap.value,contextual:f.ctx.checked,clipboard:f.clipboard.checked,englishUI:f.englishUI.checked,translateSentences:f.literal.checked,width:+f.width.value,height:+f.height.value,font:+f.font.value,pin:f.pin.checked,immerse:f.immerse.checked})}}>
 <div className="label">PREFERENCES</div><h2>{en?'Settings':'偏好设置'}</h2>
 <button type="button" className="usageLink" onClick={()=>show(true)}><svg width="25" height="25" viewBox="0 0 24 24" stroke="currentColor" strokeWidth="2.4"><path d="M4 20V12 M10 20V4 M16 20V9 M22 20V6"/></svg><b>{en?"Token analytics":"Token 用量分析"}</b><span>{fmt(u.Total)} tokens</span> →</button>
  <section className="scopeBox">
  <label htmlFor="selectionScope">{en?'Selection scope':'划词范围'}</label>
  <select id="selectionScope" value={scope} onChange={e=>setScope(e.target.value)}>
   <option value="codex">{en?'Codex only':'仅 Codex'}</option>
   <option value="global">{en?'All compatible apps':'全局 · 所有兼容应用'}</option>
   <option value="custom">{en?'Selected apps only':'自定义 · 仅指定应用'}</option>
  </select>
  {scope!=='codex'&&<>
   <label htmlFor="processList">{scope==='global'?(en?'Excluded apps (optional)':'排除应用（选填）'):(en?'Allowed apps':'允许划词的应用')}</label>
   <input id="processList" type="text" required={scope==='custom'} pattern={scope==='custom'?'.*[^\\s,;，；].*':undefined} value={scope==='custom'?allowed:blocked} onChange={e=>(scope==='custom'?setAllowed:setBlocked)(e.target.value)} placeholder={scope==='custom'?'Codex, chrome, msedge, ChatGPT':'WeChat, Outlook'}/>
   <small>{en?'Enter process names from Task Manager → Details, separated by commas. Browsers include all tabs. Selected text and enabled context may be sent to DeepSeek.':'填写任务管理器「详细信息」里的进程名，用逗号隔开，可带 .exe。浏览器包含所有标签页。选区和已开启的语境可能发送到 DeepSeek，请避开敏感内容。'}</small>
  </>}
  <div hidden={scope==='codex'}><label className="opt"><input name="extendedCopy" type="checkbox" defaultChecked={d.opt.ExtendedCopy}/>{en?'Extend clipboard fallback to other apps when enabled':'剪贴板回退开启时，也允许其他应用自动复制'}</label></div>
 </section>
 <div className="fields">{[['width',d.opt.Width,380,760],['height',d.opt.Height,320,850],['font',d.opt.Font,13,26],['cap',d.limit,10,2000]].map(([name,v,min,max],i)=><Slider key={name} name={name} initial={v} min={min} max={max} label={(en?["Width","Height","Popup text size","Character limit"]:["浮窗宽度","浮窗高度","浮窗字号","字符上限"])[i]} unit={i===3?(en?"chars":"字符"):"px"}/>)}</div>
 <label className="opt"><input type="checkbox" name="pin" defaultChecked={d.opt.Pin}/>{en?'Keep popup pinned':'固定浮窗 · 拖动顶栏调整位置'}</label>
 <label className="opt"><input type="checkbox" name="englishUI" defaultChecked={en}/>English interface · 英文界面</label>
 <label className="opt"><input type="checkbox" name="immerse" defaultChecked={d.opt.Immerse}/>{en?'English definitions only':'单词和短语只显示英英释义'}</label>
 <label className="opt"><input type="checkbox" name="literal" defaultChecked={d.opt.TranslateSentences}/>{en?'Translate English sentences into Chinese (off: simplify in English)':'英文句子译成中文（关闭后用简易英文改述）'}</label>
 <label className="opt"><input type="checkbox" name="clipboard" defaultChecked={d.opt.Clipboard}/>{en?'Allow clipboard fallback':'辅助功能读取失败时允许自动复制选区'}</label>
 <label className="opt"><input type="checkbox" name="ctx" defaultChecked={d.contextual}/>{en?'Context and collocations':'语境翻译与固定搭配识别'}</label>
 <label className="api">DeepSeek API Key<input type="password" autoComplete="off" name="token" required={!d.configured} placeholder={d.configured?(en?'Saved · leave blank to keep':'已配置 · 留空保持不变'):'API Key'}/></label>
 <p>{en?'Selections and up to 300 context characters go to DeepSeek. Saving a word sends a separate request. Clipboard fallback may copy text. Avoid sensitive selections.':'选区与启用语境时最多 300 字符的原句会发送到 DeepSeek。首次收藏单独请求一次。读取失败时可能自动复制，请避开敏感内容。'}</p>
 <button className="primary">{en?'Save settings':'保存设置'}</button></form></>
}

export { Settings };
