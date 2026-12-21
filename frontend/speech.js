const m=require('../tools/tts/package')
m.loadConfig(require('../tools/tts/package/src/mespeak_config.json'))
m.loadVoice(require('../tools/tts/package/voices/en/en-rp.json'))
self.onmessage=e=>{
 try{const a=m.speak(e.data,{rawdata:'array',speed:145});self.postMessage(new Uint8Array(a).buffer)}catch{self.postMessage(null)}
}
