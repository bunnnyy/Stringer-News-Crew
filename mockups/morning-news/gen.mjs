// Builds the three morning-news option pages. Run: node mockups/morning-news/gen.mjs
import fs from 'node:fs';
const dir = new URL('.', import.meta.url);
const screen = (inner, w, h) => `<div class="screen" style="transform:scale(${(w / 1280).toFixed(4)})">${inner}</div>`;
const choice = `<canvas class="fpv" data-vibe="aired"></canvas><div class="dim"></div><div class="ask">WHICH STORY RUNS AT SIX?</div>
  <div class="opt" style="left:80px"><h4>WHAT REALLY HAPPENED</h4><div class="ch honest">CAR HITS POLE ON 4TH</div><div class="mult">x1.0</div><div class="why">True. Nobody will remember it.</div><b class="key">1</b></div>
  <div class="opt sel" style="left:660px"><h4>YOUR STORY</h4><div class="ch sens">FAMILY TRAGEDY ON 4TH: WHO'S NEXT?</div><div class="mult" style="color:#f0962f">x1.4</div><div class="why">Not true. Everyone will remember it.</div><b class="key">2</b></div>`;
const broadcast = `<canvas class="fpv" data-vibe="aired"></canvas><div class="scan"></div>
  <div class="bug">METRO 9 MORNING<small>EYEWITNESS</small></div><div class="live"><i></i>LIVE 6:04</div>
  <div class="anchor">"Good morning. Tragedy struck early on 4th Street."</div>
  <div class="lower"><div class="ch">FAMILY TRAGEDY ON 4TH: WHO'S NEXT?</div><div class="sub">4TH AND GARNET &middot; EXCLUSIVE FOOTAGE</div></div>
  <div class="wipe" style="top:300px"></div>`;
const paid = (paper) => `<div class="paid"${paper ? ' style="background:#ddd6c4; color:#23262d"' : ''}><div class="big"${paper ? ' style="color:#3e6e30; text-shadow:none"' : ''}>PAID $1,310</div>
  <table${paper ? ' style="color:#23262d"' : ''}><tr><td>Grade A, clip 3</td><td>$300</td></tr><tr><td>Tags: tragedy, spectacle</td><td>+$120</td></tr><tr><td>Exclusive: no rivals on scene</td><td>+$100</td></tr>
  <tr><td>The lie: big</td><td>x1.8</td></tr><tr><td>Chyron: your story</td><td>x1.4</td></tr></table>
  <div class="line"${paper ? ' style="color:#5a5d66"' : ''}>"Rent: covered. Conscience: pending."</div><div class="again"${paper ? ' style="color:#23262d"' : ''}><b${paper ? ' style="border-color:#23262d"' : ''}>R</b>GO AGAIN</div></div>`;
const head = (t, extra) => `<!DOCTYPE html>\n<html lang="en">\n<head>\n<meta charset="utf-8">\n<title>Morning news ${t}</title>\n<link rel="stylesheet" href="../_kit/kit.css">\n<link rel="stylesheet" href="news.css">\n<style>${extra}</style>\n</head>\n<body>\n<div class="sheet">\n`;
const tail = (label, notes) => `<div class="notes"><h2>${label.toUpperCase()} (annotation)</h2>${notes.map((n) => `<p>${n}</p>`).join('')}</div>\n</div>\n<script src="../art-characters/chars2.js"></script>\n<script src="../vibe/fpv.js"></script>\n</body>\n</html>\n`;
const panel = (x, y, w, h, inner, label, cls = '', lx = x) => `<div class="step" style="left:${lx}px; top:${y - 26}px">${label}</div><div class="wrap ${cls}" style="left:${x}px; top:${y}px; width:${w}px; height:${h}px">${screen(inner, w, h)}</div>`;

// A - Edit Bay: three CRTs in the garage edit bay, ON AIR lamp, tape deck
fs.writeFileSync(new URL('1-edit-bay.html', dir), head('A - Edit Bay', `
  .page { background: radial-gradient(ellipse at 40% 40%, #2a2230 0%, #120f16 60%, #08070a 100%); }
  .crt { position: absolute; background: #1e1c20; border-radius: 34px; box-shadow: inset 0 0 0 6px #2e2a30, 0 10px 0 #050406; }
  .crt .wrap { border-radius: 22px; box-shadow: inset 0 0 60px rgba(0,0,0,.8); }
  .desk { position: absolute; left: 0; right: 0; top: 900px; bottom: 0; background: linear-gradient(#4a3220, #2e2016); }
  .deck { position: absolute; top: 925px; height: 60px; background: #111014; border: 4px solid #2e2a30; }
  .deck i { position: absolute; top: 18px; width: 70px; height: 20px; background: #050406; border: 3px solid #3e3a44; }
  .onair { position: absolute; left: 1290px; top: 820px; font-family: "Pixel"; font-size: 22px; color: #fff; background: #c8383a; padding: 10px 16px; box-shadow: 0 0 40px rgba(220,60,50,.8); }
  .mug { position: absolute; left: 1700px; top: 880px; width: 70px; height: 80px; background: #c9bf94; border-radius: 0 0 12px 12px; }`) +
  `<div class="page">
  <div class="crt" style="left:28px; top:70px; width:1210px; height:700px"></div>
  ${panel(52, 94, 1162, 652, broadcast, '2 THE BROADCAST', '', 640)}
  <div class="crt" style="left:1262px; top:70px; width:630px; height:370px"></div>
  ${panel(1280, 88, 594, 334, choice, '1 CHOOSE THE STORY')}
  <div class="crt" style="left:1262px; top:470px; width:630px; height:370px" ></div>
  ${panel(1280, 488, 594, 334, paid(false), '3 PAID')}
  <div class="desk"></div><div class="deck" style="left:200px; width:520px"><i style="left:40px"></i><i style="left:150px"></i><i style="left:260px"></i></div>
  <div class="onair" style="top:860px">ON AIR</div><div class="mug"></div>
  <div class="option suggested">A - Edit Bay</div></div>\n` +
  tail('A - Edit Bay', ['<b>Where.</b> Back in your garage edit bay at dawn: three old monitors, a tape deck, an ON AIR lamp. You pick which story to send, watch it go out on the big monitor, and the pay comes up on the third.',
    '<b>Flow.</b> 1 choose the story (true x1.0 or yours x1.4, keys 1/2) &gt; 2 the broadcast: your best clip as stills in a METRO 9 MORNING frame, anchor line, lower-third chyron, VHS wipes between stills &gt; 3 PAID with the breakdown and [R] GO AGAIN.',
    '<b>Why.</b> The payoff happens in a place you own; the edit bay can grow later (editing, tiers). Grim and deadpan: you watch your lie air, alone, with cold coffee.']));

// B - Full Screen: the three steps edge to edge
fs.writeFileSync(new URL('2-full-screen.html', dir), head('B - Full Screen', `.page { background: #050406; }`) +
  `<div class="page">
  ${panel(40, 80, 1180, 664, broadcast, '2 THE BROADCAST (FULL SCREEN)', '', 640)}
  ${panel(1260, 80, 620, 349, choice, '1 CHOOSE THE STORY')}
  ${panel(1260, 470, 620, 349, paid(false), '3 PAID')}
  <div class="option">B - Full Screen</div></div>\n` +
  tail('B - Full Screen', ['<b>Where.</b> No place: when the take ends, the screen cuts straight to the choice, then the broadcast fills the whole screen like a real TV segment, then the pay card.',
    '<b>Flow.</b> Same three steps as A, full screen, heavy VHS look.',
    '<b>Why.</b> Fastest and clearest; cheapest to build. Less of a ritual: it reads as a menu sequence rather than a moment.']));

// C - Kitchen TV at 6 AM: watch it on a small TV at dawn; choose by texting the station; pay stub on the counter
fs.writeFileSync(new URL('3-kitchen-tv.html', dir), head('C - Kitchen TV', `
  .page { background: linear-gradient(#2a2a36 0%, #3a3a46 60%, #4a3a2a 60%, #3a2c20 100%); }
  .tiles { position: absolute; left: 0; right: 0; top: 0; height: 650px; background: repeating-linear-gradient(90deg, rgba(0,0,0,.18) 0 3px, transparent 3px 90px), repeating-linear-gradient(180deg, rgba(0,0,0,.18) 0 3px, transparent 3px 90px); }
  .win { position: absolute; left: 1380px; top: 60px; width: 420px; height: 300px; background: linear-gradient(#3f5a9a, #c8889a 70%, #f0b070); border: 14px solid #1e1c20; }
  .win::after { content: ""; position: absolute; left: 0; right: 0; top: 140px; height: 10px; background: #1e1c20; }
  .tv { position: absolute; left: 140px; top: 120px; width: 1000px; height: 640px; background: #5a3a22; border-radius: 30px; box-shadow: 0 14px 0 #2a1a10; }
  .tv::after { content: ""; position: absolute; right: 36px; top: 120px; width: 40px; height: 40px; border-radius: 50%; background: #2a1a10; box-shadow: 0 70px 0 #2a1a10; }
  .phone { position: absolute; left: 1290px; top: 380px; width: 600px; height: 300px; background: #c9bf94; border-radius: 26px; padding: 26px; }
  .stub { position: absolute; left: 1230px; top: 712px; width: 640px; height: 360px; transform: rotate(-3deg); box-shadow: 8px 8px 0 rgba(0,0,0,.5); }
  .mug { position: absolute; left: 1120px; top: 760px; width: 90px; height: 100px; background: #e6e0d2; border-radius: 0 0 14px 14px; }`) +
  `<div class="page"><div class="tiles"></div><div class="win"></div>
  <div class="tv"></div>
  ${panel(180, 160, 800, 450, broadcast, '2 THE BROADCAST, ON THE KITCHEN TV')}
  <div class="phone"><div style="font-family:Pixel; font-size:13px; color:#3a3520; margin-bottom:10px">1 TEXT THE STATION</div>
    <div style="background:#9ab088; height:220px; padding:14px; font-family:Term; font-size:26px; color:#1a2214; line-height:1.15">METRO 9 DESK:<br>which line runs?<br><br>[1] CAR HITS POLE ON 4TH<br><span style="background:#1a2214; color:#9ab088">[2] FAMILY TRAGEDY ON 4TH: WHO'S NEXT?</span></div></div>
  <div class="stub">${screen(paid(true), 640, 360)}</div><div class="mug"></div>
  <div class="step" style="left:1234px; top:688px">3 THE PAY STUB</div>
  <div class="option">C - Kitchen TV at 6 AM</div></div>\n` +
  tail('C - Kitchen TV at 6 AM', ['<b>Where.</b> Home at dawn: you text the station which line to run, then watch it on the small kitchen TV with a coffee; the pay stub lies on the counter.',
    '<b>Flow.</b> Same three steps, all as things in the room (phone, TV, paper).',
    '<b>Why.</b> Most grounded and the most grim: your night ends alone in a kitchen watching your lie. Costs a kitchen scene; the TV is small on screen.']));
console.log('written');
