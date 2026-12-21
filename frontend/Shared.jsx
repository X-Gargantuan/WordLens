const {useState,useEffect}=React
const send=(action,data={})=>chrome.webview.postMessage({action,...data})
const paths={
 book:'M12 6Q7 3 2 5V19Q7 17 12 20Q17 17 22 19V5Q17 3 12 6V20',
 sound:'M3 9H7L12 5V19L7 15H3Z M16 9Q19 12 16 15 M19 6Q25 12 19 18',
 search:'M17 10A7 7 0 1 1 3 10A7 7 0 1 1 17 10M15 15L21 21',
 save:'M6 3H18V21L12 17L6 21Z',
 close:'M6 6L18 18M18 6L6 18',full:'M4 9V4H9M15 4H20V9M20 15V20H15M9 20H4V15',
 settings:'M3 7H7M11 7H21M3 17H13M17 17H21M11 7A2 2 0 1 1 7 7A2 2 0 1 1 11 7M17 17A2 2 0 1 1 13 17A2 2 0 1 1 17 17',
 arrow:'M5 12H19M13 6L19 12L13 18'
}
function Icon({name}){return <svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round"><path d={paths[name]}/></svg>}
function Brand(){return <strong><img src="wordlens.svg" width="28" height="28" alt="" draggable="false"/> WordLens</strong>}

export { send,Icon,Brand };
