// Only runs for /download/ (see _routes.json). Every other address is a plain file, and _headers holds its safety rules.
// The download is larger than one file may be here, so it is stored in pieces and joined on the way out.
const SAFE={"x-content-type-options":"nosniff","strict-transport-security":"max-age=31536000; includeSubDomains","content-security-policy":"default-src 'none'","x-frame-options":"DENY","referrer-policy":"no-referrer","cross-origin-resource-policy":"same-origin"};
const no=(status,extra)=>new Response(null,{status,headers:{...SAFE,...extra}});
export default{async fetch(req,env){const u=new URL(req.url);if(!u.pathname.startsWith("/download/"))return env.ASSETS.fetch(req);
 if(req.method!=="GET"&&req.method!=="HEAD")return no(405,{allow:"GET, HEAD"});
 const info=await(await env.ASSETS.fetch(new URL("/dl/info.json",u))).json();if(u.pathname!=="/download/"+info.name)return no(404);
 const head={...SAFE,"content-type":info.name.endsWith(".zip")?"application/zip":"application/vnd.microsoft.portable-executable","content-disposition":`attachment; filename="${info.name}"`,"content-length":String(info.size),"cache-control":"no-cache"};
 if(req.method==="HEAD")return new Response(null,{headers:head});
 const{readable,writable}=new FixedLengthStream(info.size);const send=async()=>{for(const p of info.parts){const r=await env.ASSETS.fetch(new URL("/dl/"+p,u));if(!r.ok)throw new Error("part missing");await r.body.pipeTo(writable,{preventClose:true})}await writable.close()};send().catch(e=>writable.abort(e).catch(()=>{}));return new Response(readable,{headers:head})}};
