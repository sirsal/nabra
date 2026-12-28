"""Sixteen pieces for one oud.
Old melodies nobody owns, each set in the mood of a kind of game music (melody only: no lyrics, no one's arrangement, no recording):
  1 Lamma bada: Andalusian-style muwashshah, author unknown, sometimes credited to al-Maslub (19th century).
  3 Uskudar: anonymous Ottoman-era tune, written down by 1919. Not called "Ya banat Iskandaria", that Arabic version is newer.
  4 Tal'at ya mahla nourha: Sayed Darwish, 1892-1923.
  5 Moonlight: Beethoven, 1801 (the piano in Resident Evil).  6 Korobeiniki: Russian folk song (the Tetris tune).
  7 Drunken sailor: sea shanty (Assassin's Creed Black Flag).  8 Dies irae: opening of the medieval chant; what follows it here is new.
2 and 9-16: original pieces; no melody is taken from any song or game.
Bint el Shalabiya was removed on purpose: the tune is called traditional, but the Rahbani brothers are credited with the known version.
Run: python music/pieces.py <temp folder>. Writes site/music/1.mp3..16.mp3 and site/music/notes.json (names, and when each string moves)."""
import sys, os, json, subprocess, wave, numpy as np
from concurrent.futures import ProcessPoolExecutor
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.environ.get("OUT") or os.path.join(HERE, "..", "site", "music"); SR = 44100
class Piece:
    def __init__(z, beat, seed): z.B, z.ev, z.kn, z.r, z.end = beat, [], [], np.random.default_rng(seed), 1e9
    def at(z, b): return .06 + b * z.B + .5 * z.B * max(0, b - z.end) ** 1.4 * .35   # slows down after z.end
    def n(z, b, m, v, loose=.007, till=None): z.ev.append((max(0, z.at(b) + z.r.uniform(-loose, loose)), m, v, till and z.at(till)))  # till: the finger lifts, the string stops
    def roll(z, b, ms, v, gap=.06):
        for i, m in enumerate(ms): z.ev.append((z.at(b) + i * gap, m, v * (1 - .05 * i), None))
    def trem(z, b, d, m, v=.5, rate=.085):
        k = int((z.at(b + d) - z.at(b) - .2) / rate)
        for i in range(1, max(1, k)): z.ev.append((z.at(b) + .1 + i * rate + z.r.uniform(-.004, .004), m, v * (.35 + .65 * np.sin(np.pi * i / k)) + .04 * (i % 2), None))
    def sing(z, b, notes, v=.85, grace=True, trem=99):
        for m, d in notes:
            if m:
                last = getattr(z, "last", 0)
                if grace and d >= 1.5 and 0 < abs(last - m) <= 3: z.ev.append((max(0, z.at(b) - .075), last, v * .42, z.at(b)))   # slides in from the note before
                z.n(b, m, v * (1 if d >= 1 else .85), .004, b + d if d < 4 else None); d >= trem and z.trem(b, d, m, v * .6); z.last = m
            b += d
        return b
def woven():
    p = Piece(.58, 33); p.end = 45
    C = [(38,57,62,65),(38,57,62,65),(38,57,62,65),(36,57,62,65),(46,58,62,65),(45,57,61,64),(43,58,62,67),(48,58,60,64),(41,57,60,65),(45,55,61,64),(38,57,62,65),(43,58,62,67),(46,58,62,65),(45,57,60,65),(43,58,62,64),(45,55,61,64),(38,57,62,65)]
    for b, c in enumerate(C):
        for i, (k, v) in enumerate(((0,.62),(1,.28),(2,.36),(3,.3),(2,.34),(1,.27))): p.n(b*3+i*.5, c[k], v)
    b = 6
    for bar in [[(69,2),(70,1)],[(69,1),(65,1),(62,1)],[(65,2),(67,1)],[(64,3)],[(67,1.5),(69,.5),(70,1)],[(72,1.5),(70,.5),(67,1)],[(69,2),(65,1)],[(64,1),(61,1),(64,1)],[(69,1),(74,2)],[(70,1.5),(69,.5),(67,1)],[(65,1),(70,1),(74,1)],[(72,2),(69,1)],[(70,1),(67,1),(64,1)],[(69,1.5),(67,.5),(61,1)],[(62,3)]]: b = p.sing(b, bar, .95, trem=2 if b in (15, 30, 39) else 99)
    p.roll(51, (38,45,50,57,62,65), .62, .09); return p, dict(dark=5200, drive=1.6)
def plain():
    p = Piece(.95, 5); p.end = 28
    for i, (a, q) in enumerate(((38,45),(36,43),(41,48),(38,45),(41,48),(43,50),(45,52),(38,45))): p.roll(i*4, (a, q, a+12), .8, .11); p.n(i*4+2, q, .4); p.n(i*4+3, a+12, .3)
    b = 0
    for bar in [[(0,1),(62,1),(64,.5),(65,1.5)],[(67,1.5),(65,.5),(60,2)],[(69,3),(67,1)],[(64,.5),(62,3.5)],[(69,1.5),(70,.5),(72,2)],[(74,3),(72,1)],[(69,1),(67,1),(64,1),(61,1)],[(62,4)]]:
        for m, d in bar:
            if m and d >= 2: p.n(b + .05, m - 7 if m != 60 else 55, .3)
            p.sing(b, [(m, d)], .9, trem=3); b += d
    p.roll(32, (38,45,50,57,62), .6, .13); return p, dict(dark=4600, drive=1.4)
def gothic():
    p = Piece(.235, 13); p.end = 90
    Dm,Bb,Cd,Gm,Gd,A = (38,57,62,65),(46,58,62,65),(49,55,58,64),(43,58,62,67),(44,56,59,65),(45,57,61,64)
    for b, c in enumerate([Dm,Dm,Bb,Cd,Dm,Gm,Dm,A,Dm,Cd,Gm,Gd,A,A,Cd,Dm]):
        for i, (k, v) in enumerate(((0,.85),(1,.4),(2,.45),(3,.55),(2,.45),(1,.4))): p.n(b*6+i, c[k], v * (.75 if b < 4 else .7))
        if b > 7: p.n(b*6+3, c[0], .5)
    b = 24
    for bar in [[(69,3),(68,3)],[(70,6)],[(69,3),(67,3)],[(65,2),(64,2),(61,2)],[(74,6)],[(73,3),(70,3)],[(67,3),(70,3)],[(68,6)],[(69,2),(70,2),(69,2)],[(67,2),(65,2),(64,2)],[(65,3),(61,3)],[(62,6)]]: b = p.sing(b, bar, 1, trem=6)
    p.roll(96, (38,45,50,53,57,62), .9, .05); return p, dict(dark=6000, drive=2.0)
def ember():
    p = Piece(.72, 8); p.end = 45; Am,F,C,G,E = (45,57,60),(41,57,60),(48,55,64),(43,55,59),(40,56,59)
    M = [[(69,1),(71,1),(72,1)],[(72,2),(69,1)],[(67,2),(64,1)],[(62,3)],[(64,1),(69,1),(71,1)],[(72,1.5),(71,.5),(69,1)],[(68,2),(64,1)],[(69,3)]]
    for r in (0, 1):
        for b, (c, bar) in enumerate(zip([Am,F,C,G,Am,F,E,Am], M)):
            o = r*24 + b*3; p.n(o, c[0], .6); p.n(o+1, c[1], .3); p.n(o+2, c[2], .3)
            if r: p.n(o+1.5, c[2], .2); p.n(o+2.5, c[1], .2); p.sing(o+.02, [(bar[0][0]-(3 if b in (0,1,5,7) else 4 if b in (2,4,6) else 3), 1)], .35, False)
            p.sing(o, bar, .72 if r == 0 else .85, trem=3 if r and b == 3 else 99)
    p.roll(48, (45,52,57,60,64,69), .5, .12); return p, dict(dark=4200, drive=1.2)
def cartridge():
    p = Piece(.4, 64); D,A,Bm,G = (50,57,62,66),(45,57,61,64),(47,59,62,66),(43,59,62,67)
    M = [[(74,.5),(78,.5),(81,1),(78,.5),(74,.5),(76,1)],[(73,.5),(76,.5),(81,1),(76,.5),(73,.5),(69,1)],[(74,.5),(78,.5),(83,1),(81,.5),(78,.5),(74,1)],[(79,.5),(78,.5),(76,1),(74,1),(71,1)],[(74,.5),(74,.5),(76,.5),(78,1.5),(81,1)],[(79,.5),(78,.5),(76,1),(73,1),(69,1)],[(71,.5),(74,.5),(78,1),(76,.5),(74,.5),(71,1)],[(73,1),(76,1),(74,2)]]
    for r in (0, 1):
        for b, (c, bar) in enumerate(zip([D,A,Bm,G,D,A,G,A], M)):
            o = r*32 + b*4; d = D if b == 7 else c
            for i, k in enumerate((0,2,3,2,1,2,3,2)): p.n(o+i*.5, (c if i < 4 else d)[k], .5 if k == 0 else .27, .004)
            if r: p.n(o+2, d[0], .42); [p.n(o+i+.75, d[3], .16, .003) for i in range(4)]
            p.sing(o, bar, .8, False)
    p.roll(64, (38,50,57,62,66,74), .8, .045); return p, dict(dark=6500, drive=1.5)
def coffee():
    p = Piece(.33, 21); p.end = 74; bars = ((38,57,62,65),3),((36,55,60,64),3),((43,58,62,67),3),((45,57,61,64),4)
    for cyc in range(6):
        o = cyc * 13
        for c, ln in bars:
            for i in range(ln * 2): p.n(o + i*.5, c[0] if i == 0 else c[(1,2,3,2)[(i-1) % 4]], .72 if i == 0 else .36 + .08 * (i % 2 == 0), .004)
            o += ln
    for cyc, line in ((1,[(65,3),(64,2),(62,1),(58,3),(61,2),(64,2)]),(2,[(69,3),(67,2),(64,1),(70,2),(67,1),(69,4)]),(3,[(74,2),(72,1),(72,2),(67,1),(70,3),(69,2),(73,2)]),(4,[(74,3),(76,2),(72,1),(70,1),(69,1),(67,1),(69,4)]),(5,[(65,3),(67,2),(64,1),(65,1),(64,1),(62,1),(61,4)])): p.sing(cyc*13, line, .95, cyc > 2, trem=4)
    p.roll(78, (38,45,50,57,62,65), .8, .06); return p, dict(dark=7000, drive=1.7)
def street():
    p = Piece(.46, 99); R = [[(0,74),(3,74),(6,77),(8,74),(11,72),(14,69)],[(0,70),(3,70),(6,74),(8,70),(11,69),(14,65)],[(0,74),(3,74),(6,77),(8,79),(11,77),(14,74)],[(0,72),(2,70),(4,69),(7,68),(10,69),(14,62)]]
    W = [(38,38,41),(46,46,43),(38,38,41),(45,45,37)]
    for b in range(14):
        w, r = W[b % 4], R[b % 4]; o = b * 4; v = .8 if b >= 2 else .55
        for s, m in r: p.n(o+s/4, m, v, .003); b >= 6 and p.n(o+s/4+.01, m-12, .4, .003)
        if b >= 2:
            for s, m in zip((0, 6, 10), w): p.n(o+s/4, m, 1, .002); p.n(o+s/4+.02, m+12, .55, .002)
            for s, k in ((0,1),(4,.55),(6,.8),(10,.8),(12,.6),(15,.35)): p.kn.append((p.at(o+s/4), k, s in (4, 12)))
    p.roll(56, (38,45,50,53,57,62), 1, .03); return p, dict(dark=6000, drive=3.4)
# ---- old melodies. (note, length in eighths); a bar that does not add up stops the script
def bars(size, *bs):
    for k, b in enumerate(bs): assert abs(sum(d for _, d in b) - size) < 1e-9, (k, sum(d for _, d in b))
    return list(bs)
def h(*m): return [(x, .5) for x in m]
def e(*m): return [(x, 1) for x in m]
def back(p, b, chords, size, pattern, v):   # chords: (start, voicing); pattern: (time, chord note, loudness)
    for t, k, w in pattern:
        c = [c for at, c in chords if at <= t][-1]; p.n(b + t, c[k], v * w, .005)
def lamma():
    p = Piece(.31, 1); p.end = 188; Gm,D,Cm,Eb,Bb,F = (43,55,58,62),(38,54,57,62),(48,55,60,63),(51,58,63,67),(46,53,58,62),(41,53,57,60)
    turn = h(69,67,67,66); rise = [(67,2)] + h(69,70) + h(72,70,70,69) + turn + [(67,2)]
    M = bars(10, rise + [(62,1)], rise + h(69,70), [(72,2),(74,1),(70,1.5),(69,.5)] + turn + [(67,2),(69,1)], [(78,2),(79,1),(75,1.5),(74,.5)] + h(75,74,75,78) + [(74,2)] + h(75,74), [(72,2)] + h(74,72) + [(70,1.5),(69,.5)] + turn + [(67,2),(62,1)],
        [(67,2)] + h(69,70) + h(72,70,70,69) + h(69,67,66,69) + [(67,2),(62,1)], [(67,2)] + h(69,70) + h(72,70,70,69) + h(69,67,66,69) + [(67,2),(70,1)], [(70,2),(70,1),(70,2),(70,1)] + h(69,72) + [(70,2)] + h(70,72), [(74,2),(72,1)] + h(74,72,70,69) + h(70,69,67,70) + [(69,2),(65,1)],
        [(67,2)] + h(67,69) + [(70,2)] + h(70,72,69,72) + [(70,2)] + h(69,70), [(72,1.5),(70,.5)] + h(72,74) + h(74,70,70,69) + turn + [(67,2)] + h(69,67), [(66,2),(67,1),(66,.5),(63,1),(62,.5)] + h(63,62,63,66) + [(62,2)] + h(75,74), [(72,2),(74,1),(70,1.5),(69,.5)] + turn + [(67,2),(62,1)])
    a, c, x = [(0,Gm),(5,D),(7,Gm)], [(0,Cm),(3,Gm),(5,D),(7,Gm)], [(0,D),(3,Eb),(7,D)]
    C = [a,a,c,x,c,a,a,[(0,Gm),(5,Eb),(7,Bb)],[(0,Bb),(5,Gm),(7,F)],[(0,Eb),(5,F),(7,Bb)],c,[(0,D),(3,Cm),(7,D)],c]
    flow = [(0,0,1),(1,1,.4),(2,2,.5),(3,3,.45),(4,2,.4),(5,0,.75),(6,1,.45),(7,0,.7),(8,2,.45),(9,1,.4)]; fast = flow + [(t + .5, k, .3) for t, k in ((1,2),(2,3),(3,2),(4,1),(6,2),(8,3),(9,2))]
    b = 0
    for q in ([(0,Gm),(5,Eb)], [(0,Cm),(5,D)]): back(p, b, q, 10, flow, .62); b += 10
    p.sing(19, [(62,1)], .8)
    for k in list(range(13)) + [0, 1, 2, 3, 4]:   # the whole song, then its first verse again, fuller
        full = b >= 150; back(p, b, C[k], 10, fast if full else flow, .5 if full else .46); line = M[k]
        if b >= 190: line = line[:-1] + [(0,1)]
        if full: [p.n(b + t + .02, m - 12, .3, .004) for t, m in ((0, line[0][0]), (7, 67 if k != 3 else 74))]
        p.sing(b, line, .95 if full else .88, True, 2 if full else 99)
        if b >= 70:
            for t, w, tap in ((0,.75,0),(3,.55,1),(5,.6,0),(6,.6,0),(7,.6,1)): p.kn.append((p.at(b + t), w * .75, tap))   # samai thaqil
        b += 10
    p.roll(b, (43,50,55,58,62,67), .8, .09); return p, dict(dark=5200, drive=1.6)
def castle():
    p = Piece(.29, 2); p.end = 124; Cm,Fm,G,Dd = (48,55,60,63),(41,56,60,65),(43,55,59,62),(47,56,59,62)
    M = bars(4, [(72,2)] + h(71,68) + [(67,1)], [(68,1)] + h(65,67) + [(68,2)], e(67,63) + h(65,63) + [(62,1)], h(62,63,65,62) + [(63,2)], [(72,1.5),(74,.5),(75,1),(74,1)], h(72,71,68,71) + [(67,2)], e(65,68) + h(67,65) + [(63,1)], [(62,4)],
        [(63,1.5),(65,.5),(67,1),(72,1)], e(71,68) + h(67,65) + [(67,1)], h(68,67,65,63) + e(62,59), [(60,4)])
    C = [[(0,Cm),(2,G)],[(0,Fm)],[(0,Cm),(2,G)],[(0,Dd),(2,Cm)],[(0,Cm)],[(0,G)],[(0,Fm),(2,Cm)],[(0,G)],[(0,Cm)],[(0,Dd),(2,G)],[(0,Fm),(2,G)],[(0,Cm)]]
    low = [(48,60,63,67),(47,59,62,67),(46,58,62,67),(45,57,60,63),(44,56,60,63),(43,55,59,65)]; pat = [(0,0,1),(.5,1,.45),(1,2,.5),(1.5,3,.65),(2,2,.5),(2.5,1,.45),(3,3,.6),(3.5,2,.4)]
    b = 0
    def fall(v):   # the gothic stair: the bass walks down in half steps
        nonlocal b
        for c in low: back(p, b, [(0,c)], 4, pat, v); b += 4
    fall(.75)
    for r in (0, 1):
        for bar, c in zip(M, C):
            back(p, b, c, 4, pat, .46 if r == 0 else .54); p.sing(b, bar, .95 if r == 0 else 1, True, 2)
            if r:
                t = 0
                for m, d in bar: d >= 1 and p.n(b + t + .02, m - 12, .38, .004); t += d
                for q, w, tap in ((0,.85,0),(1.5,.55,1),(3,.6,1)): p.kn.append((p.at(b + q), w * .8, tap))   # malfuf
            b += 4
        if r == 0: fall(.6)
    p.roll(b, (36,43,48,55,60,63), .95, .05); return p, dict(dark=6000, drive=1.9)
def uskudar():
    p = Piece(.44, 3); p.end = 72; Cm,Fm,G,Ab,Bb = (48,55,60,63),(41,56,60,65),(43,55,59,62),(44,56,60,63),(46,53,58,62)
    a = [[(60,1.5),(67,.5),(67,1),(67,1)], h(68,67,68,70) + e(67,67), [(65,1)] + h(65,65) + e(63,65)]; run = h(67,68,67,65) + h(63,62) + [(60,1)]; k = [(60,1.5),(62,.5),(63,1),(65,1)]
    M = bars(4, *a, run, *a, [(67,4)], k, run, h(62,65,63,62) + h(62,60,59,60), [(62,4)], k, run, h(62,65,63,62) + h(62,60,60,59), [(60,4)])
    C = [[(0,Cm)],[(0,Fm),(2,Cm)],[(0,Fm),(2,Ab)],[(0,Cm)],[(0,Cm)],[(0,Ab),(2,Cm)],[(0,Bb),(2,Ab)],[(0,G)],[(0,Ab)],[(0,Cm)],[(0,G)],[(0,G)],[(0,Ab)],[(0,Fm),(2,Cm)],[(0,G)],[(0,Cm)]]
    slow = [(0,0,1),(1,1,.5),(1.5,2,.4),(2,3,.55),(3,2,.45),(3.5,1,.35)]; b = 0
    for c in (Cm, Ab): back(p, b, [(0,c)], 4, slow, .7); b += 4
    for i, (bar, c) in enumerate(zip(M, C)):
        back(p, b, c, 4, slow, .52); p.sing(b, bar, .88, True, 2)
        if i > 7: p.n(b + .02, bar[0][0] - (12 if bar[0][0] > 62 else 0), .3)
        b += 4
    p.roll(b, (48,55,60,63,67,72), .6, .14); return p, dict(dark=4600, drive=1.3)
def nourha():
    p = Piece(.36, 4); p.end = 124; S = 5; ch = lambda *c: tuple(x - S for x in c)
    C,Am,F,G,Em,Dm = ch(48,64,67,72),ch(45,64,69,72),ch(53,65,69,72),ch(43,62,67,71),ch(52,64,67,71),ch(50,65,69,74)
    M = bars(8, [(0,2),(76,2),(74,2),(72,2)], e(74,76,74,72,72,71) + [(72,2)], [(67,2),(72,2),(74,2),(76,2)], [(74,2),(72,1),(76,1),(74,2),(0,2)], e(0,72,72,74,76,77,76,74), e(74,76,74,72) + [(72,2),(67,2)], [(79,2),(79,1),(77,1),(76,2),(76,1),(74,1)], h(74,72,74,76) + e(74,72) + [(72,4)],
        [(0,2)] + e(76,77,79,77,76,77), e(79,77,76,77) + [(79,2),(72,2)], [(0,2),(81,2)] + e(81,79,79,77), e(77,79,76,77) + [(79,2),(0,2)], [(0,2)] + e(77,79,81,79,77,76), e(79,77,76,74,77,76) + [(74,2)], [(0,2)] + e(72,74,76,77,76,74), e(74,76,74,72) + [(72,4)])
    H = [[(0,Am)],[(0,F),(4,C)],[(0,Am)],[(0,G)],[(0,F)],[(0,Am)],[(0,Em),(4,Am)],[(0,G),(4,C)],[(0,C)],[(0,C),(4,Am)],[(0,F)],[(0,C),(4,Em)],[(0,Dm)],[(0,G)],[(0,Am),(4,F)],[(0,G),(4,C)]]
    b = 0
    for c in (Am, F): p.roll(b, (c[0], c[0] + 7) + c[1:], .8, .11); b += 4
    for i, (bar, hs) in enumerate(zip(M, H)):
        for at, c in hs:   # wide chords, like a plain opening up
            p.roll(b + at, (c[0], c[1], c[2]), .6, .09); p.n(b + at + 2, c[3], .28); len(hs) == 1 and (p.n(b + 4, c[0], .45), p.n(b + 5, c[1], .26), p.n(b + 6, c[2], .28))
        p.sing(b, [(m and m - S, d) for m, d in bar], .92, True, 2 if i in (3, 7, 11, 15) else 4)
        b += 8
    p.roll(b, tuple(x - S for x in (48,55,60,64,67,72)), .65, .13); return p, dict(dark=5000, drive=1.4)
def moonlight():
    p = Piece(.27, 5); p.end = 204; Dm,Bb,Eb,A,Am,Gm,F,C7 = (50,57,62,65),(46,58,62,65),(43,58,63,67),(45,57,61,64),(49,57,64,67),(46,58,62,67),(41,57,60,65),(48,58,60,64)
    def arp(b, *cs, v=.36):
        w = 12 / len(cs)
        for i, c in enumerate(cs):
            if i == 0 or c[0] != cs[i-1][0]: p.n(b + i * w, c[0], v * 1.55)
            for t in range(int(w)): p.n(b + i * w + t, c[1 + t % 3], v * (1 if t % 3 == 0 else .8), .005)
    knock = [(69,2.25),(69,.75)]
    T = bars(12, [(0,9)] + knock, [(69,9)] + knock, [(69,6),(70,6)], [(69,6),(67,3),(72,3)], [(65,12)]); TH = [(Dm,),(Am,),(Dm,Gm),(F,C7),(F,)]
    X = bars(12, [(69,3),(70,1),(73,2),(74,3),(73,1),(70,2)], [(74,2),(73,1),(70,3),(69,1),(70,1),(67,1),(69,3)], [(65,2),(67,1),(69,3),(70,2),(69,1),(67,1),(65,1),(64,1)], [(65,1),(64,1),(61,4),(64,2),(61,1),(57,3)]); XH = [(A,),(Gm,A),(Dm,Gm),(A,)]
    b = 0
    for cs in ((Dm,), (Dm,), (Bb, Eb), ((45,57,61,67), Dm, (45,57,62,64), (45,55,61,64))): arp(b, *cs, v=.44); b += 12
    for bar, cs in zip(T, TH): arp(b, *cs); p.sing(b, bar, .95, True, 99); b += 12
    for bar, cs in zip(X, XH):   # the oud answers in hijaz
        arp(b, *cs, v=.3); p.sing(b, bar, 1, True, 3)
        for t, w, tap in ((0,.7,0),(3,.45,1),(6,.6,0),(9,.5,1),(10.5,.35,1)): p.kn.append((p.at(b + t), w * .7, tap))
        b += 12
    for bar, cs in zip(T[:3] + bars(12, [(67,3),(64,3),(61,6)], [(62,12)]), TH[:3] + [(A,), (Dm,)]): arp(b, *cs, v=.4); p.sing(b, bar, 1, True, 6); b += 12
    p.roll(b, (38,45,50,57,62,65), .7, .1); return p, dict(dark=4800, drive=1.5)
def korobeiniki():
    p = Piece(.215, 6); p.end = 202; Am,E,Dm,C = (45,57,60,64),(40,56,59,64),(50,57,62,65),(48,55,60,64)
    M = bars(8, [(76,2),(71,1),(72,1),(74,2),(72,1),(71,1)], [(69,2),(69,1),(72,1),(76,2),(74,1),(72,1)], [(71,3),(72,1),(74,2),(76,2)], [(72,2),(69,2),(69,4)], [(0,1),(74,2),(77,1),(81,2),(79,1),(77,1)], [(76,3),(72,1),(76,2),(74,1),(72,1)], [(71,2),(71,1),(72,1),(74,2),(76,2)], [(72,2),(69,2),(69,4)]); H = [E,Am,E,Am,Dm,C,E,Am]
    N = bars(8, [(76,4),(72,4)], [(74,4),(71,4)], [(72,4),(69,4)], [(68,4),(71,4)], [(76,4),(72,4)], [(74,4),(71,4)], [(72,2),(76,2),(81,4)], [(80,8)]); NH = [Am,E,Am,E,Am,E,Am,E]
    pat = [(0,0,1),(1,2,.5),(2,3,.42),(3,2,.6),(4,0,.85),(5,1,.42),(6,3,.6),(7,2,.42)]; b = 0
    def bed(c, v, drum):
        back(p, b, [(0,c)], 8, pat, v)
        if drum:
            for t, w, tap in ((0,.85,0),(1,.5,1),(3,.55,1),(4,.8,0),(6,.6,1)): p.kn.append((p.at(b + t), w * drum, tap))   # maqsum
    for c in (Am, E): bed(c, .7, .6); b += 8
    for r in range(3):
        for bar, c in zip(N if r == 1 else M, NH if r == 1 else H):
            bed(c, .42, .8 if r else .5); p.sing(b, bar, .95, True, 3 if r == 1 else 99)
            if r == 2:
                t = 0
                for m, d in bar: m and d >= 2 and p.n(b + t + .03, m - 12, .4, .004); t += d
            b += 8
    p.roll(b, (45,52,57,60,64,69), .85, .05); return p, dict(dark=6200, drive=1.7)
def sailor():
    p = Piece(.31, 7); p.end = 108; Dm,C,A,Gm,Bb = (50,57,62,65),(48,55,60,64),(45,57,61,64),(43,58,62,67),(46,58,62,65)
    a, g = [(69,1)] + h(69,69) + [(69,1)] + h(69,69), [(67,1)] + h(67,67) + [(67,1)] + h(67,67)
    V = bars(4, a, e(69,62,65,69), g, e(67,60,64,67), a, e(69,71,72,74), e(72,69,67,64), [(62,2),(62,2)])
    W = bars(4, [(69,2),(69,1.5),(69,.5)], e(69,62,65,69), [(67,2),(67,1.5),(67,.5)], e(67,60,64,67), [(69,2),(69,1.5),(69,.5)], e(69,70,73,74), e(73,70,69,64), [(62,4)])   # the last climb bends into hijaz
    H, J = [Dm,Dm,C,C,Dm,Dm,C,Dm], [Dm,Dm,C,C,Dm,A,A,Dm]; pat = [(0,0,1),(.5,1,.4),(1,2,.5),(1.5,3,.7),(2,2,.45),(2.5,1,.4),(3,3,.65),(3.5,2,.4)]; b = 0
    for c in (Dm, Dm, C, Dm): back(p, b, [(0,c)], 4, pat, .68); b += 4
    for r in range(3):
        for bar, c in zip((V, W, V)[r] if r < 2 else V[:5] + W[5:], H if r == 0 else J):
            back(p, b, [(0,c)], 4, pat, .42); p.sing(b, bar, .92, True, 1.5 if r == 1 else 4)
            for q, w, tap in ((0,.9,0),(1.5,.55,1),(3,.6,1)): p.kn.append((p.at(b + q), w * (.55, .7, .85)[r], tap))
            if r == 2:
                t = 0
                for m, d in bar: d >= 1 and p.n(b + t + .02, m - 12, .42, .004); t += d
            b += 4
    p.roll(b, (38,45,50,57,62,65), .9, .05); return p, dict(dark=5600, drive=1.9)
def irae():
    p = Piece(.42, 8); p.end = 92; Dm,C,Gm,A,F,Bb = (38,57,62,65),(48,55,60,64),(43,58,62,67),(45,57,61,64),(41,57,60,65),(46,58,62,65)
    D1 = [(65,1),(64,1),(65,1),(62,1),(64,1),(60,1),(62,2)]
    M = bars(8, D1, [(69,1),(67,1),(69,1),(65,1),(67,1),(64,1),(65,2)], [(70,1),(69,1),(70,1),(67,1),(69,1),(65,1),(67,2)], [(69,1),(73,1),(70,1),(69,1),(67,.5),(65,.5),(64,1),(62,2)])
    H = [[(0,Dm),(4,C),(6,Dm)],[(0,F),(4,C),(6,F)],[(0,Gm),(4,F),(6,Gm)],[(0,A),(4,Gm),(5,A),(6,Dm)]]; pat = [(0,0,1),(.5,1,.4),(1,2,.45),(1.5,3,.5),(2,2,.45),(2.5,1,.4),(3,3,.5),(3.5,2,.4),(4,0,.85),(4.5,1,.4),(5,2,.45),(5.5,3,.5),(6,0,.8),(6.5,1,.4),(7,2,.45),(7.5,3,.45)]; b = 0
    for m, d in D1: p.n(b, m - 12, .95); p.n(b + .02, m - 24 if m > 60 else m - 12, .5); b += d   # the chant alone, low, like a bell
    for r in range(3):
        for bar, c in zip(M, H):
            if r == 2 and b >= 96: break
            back(p, b, c, 8, pat, (.4,.44,.46)[r]); p.sing(b, bar, .95, True, 2)
            if r:
                t = 0
                for m, d in bar: p.n(b + t + .02, m - 12, .45, .004); t += d
                for q, w, tap in ((0,.9,0),(2,.5,1),(4,.8,0),(5,.7,0),(6,.6,1)): p.kn.append((p.at(b + q), w * .75, tap))
            b += 8
    p.roll(b, (38,45,50,57,62,65), 1, .06); return p, dict(dark=5200, drive=2)
def blade():
    p = Piece(.27, 9); p.end = 136; O,G,Eb = (38,45,50,57),(43,50,55,62),(39,46,51,58)
    M = bars(8, [(74,3),(75,.5),(74,.5),(70,2),(69,2)], [(67,1),(69,1),(70,3),(69,.5),(67,.5),(63,2)], [(62,4),(0,1),(69,1),(70,1),(74,1)], [(75,2),(74,1),(70,1),(69,4)], [(79,2),(75,1),(74,1),(75,1),(74,.5),(70,.5),(69,2)], [(70,1),(69,1),(67,1),(63,1),(67,2),(69,2)], h(67,69,67,63) + [(62,2),(63,1),(62,.5),(58,.5),(57,2)], [(62,8)]); H = [O,Eb,O,G,G,Eb,G,O]
    b = 0; p.roll(0, O, .9, .04); p.trem(1, 6, 62, .55); b = 8
    for r in (0, 1):
        for bar, c in zip(M, H):
            if r == 0: p.n(b, c[0], .75); p.n(b + 4, c[1], .45); p.n(b + 6.5, c[2], .35)   # sparse: a strike, then silence
            else:
                back(p, b, [(0,c)], 8, [(t, (0,2,1,2,0,2,3,2)[t], (1,.5,.6,.5,.9,.5,.65,.5)[t]) for t in range(8)], .5)
                for t, w, tap in ((0,1,0),(1,.8,0),(3,.55,1),(4,.9,0),(6,.6,1),(7,.35,1)): p.kn.append((p.at(b + t), w * .85, tap))   # masmoudi
            p.sing(b, bar, 1, True, 3); b += 8
    p.roll(b, (38,45,50,57,62,69), 1, .03); return p, dict(dark=6000, drive=2)
SONGS = [(lamma,"لمّا بدا يتثنّى","Lamma bada"),(castle,"باب القلعة","The castle gate"),(uskudar,"درب اسكودار","The road to Uskudar"),(nourha,"طلعت يا محلى نورها","Tal'at ya mahla nourha"),(moonlight,"ضوء القمر","Moonlight"),(korobeiniki,"كوروبينيكي","Korobeiniki"),(sailor,"أغنية البحّارة","Drunken sailor"),(irae,"ترتيلة قديمة","Dies irae"),(blade,"ظل وسيف","Shadow and blade"),(woven,"نسيج","Woven"),(plain,"السهل الواسع","The wide plain"),(gothic,"شبابيك قوطية","Gothic windows"),(ember,"آخر جمرة","The last ember"),(cartridge,"شريط لعبة قديم","Old cartridge"),(coffee,"قهوة وعسل","Honey and coffee"),(street,"شارع بالليل","Night street")]
DOWN = int(os.environ.get("DOWN", 4))
def deep(m): m -= DOWN; return m + 12 if m < 36 else m   # an oud sits lower than a guitar; its lowest string is C
def fft(n): return 1 << int(np.ceil(np.log2(n)))
def render(a):
    k, T = a; p, fx = SONGS[k][0](); p.ev = [(s, deep(m), v, till) for s, m, v, till in p.ev]; r = np.random.default_rng(k + 50 if k < 4 else k + 60 if k < 9 else k - 8); ev = sorted(p.ev, key=lambda e: e[0]); n = int((ev[-1][0] + 3.6) * SR); t = np.arange(n) / SR; L, R = np.zeros(n), np.zeros(n); again = {}
    for x, (s, m, v, till) in enumerate(ev): again.setdefault(m, []).append(s)
    for x, (s, m, v, till) in enumerate(ev):
        d = np.fromfile(f"{T}/{m}-{'h' if v > .55 else 's'}{x % 3}.f32", "<f4") * v; i = int(s * SR); c = min(len(d), n - i); u = np.arange(len(d)) / SR
        nxt = min([q for q in again[m] if q > s + .02], default=None); stop = min([q for q in (till and till + .03, nxt) if q], default=None)
        if stop: d = d * np.exp(-np.maximum(u - (stop - s), 0) / (.012 if stop == nxt else .07))   # a string that is struck again or let go stops ringing
        pan = np.clip((m - 57) / 40, -.35, .35); L[i:i+c] += d[:c] * np.sqrt(.5 - pan / 2); R[i:i+c] += d[:c] * np.sqrt(.5 + pan / 2)
    for s, v, tap in p.kn:  # a hand on the wooden bowl
        u = np.arange(int(.3 * SR)) / SR; i = int(s * SR); f = 210 if tap else 74; x = v * (.95 * np.sin(2 * np.pi * (f * u + (12 if not tap else 5) * (1 - np.exp(-u * 40)) / 10)) * np.exp(-u * (16 if not tap else 34)) + .25 * r.normal(0, 1, len(u)) * np.exp(-u * 130)); L[i:i+len(u)] += x[:n-i]; R[i:i+len(u)] += x[:n-i]
    M = fft(n + SR); q = np.fft.rfftfreq(M, 1 / SR); tone = lambda x: np.fft.irfft(np.fft.rfft(x, M) * (q / (q + 25)) / (1 + (q / fx["dark"] / 1.4) ** 2), M)[:n]
    o = np.stack([tone(L), tone(R)], 1) * np.interp(t, [0, t[-1] - 1.6, t[-1]], [1, 1, 0])[:, None] ** 1.5; o = np.tanh(o / np.abs(o).max() * fx["drive"]); raw = f"{T}/s{k+1}.wav"   # dry: no echo, no reverb
    def save(x):
        with wave.open(raw, "wb") as f: f.setnchannels(2); f.setsampwidth(2); f.setframerate(SR); f.writeframes((np.clip(x, -1, 1) * 32767).astype("<i2").tobytes())
    save(o * .5); m = subprocess.run(["ffmpeg", "-hide_banner", "-i", raw, "-af", "ebur128", "-f", "null", "-"], capture_output=True, text=True).stderr; lu = float(m[m.rindex("I:") + 2:].split()[0]); g = .5 * 10 ** ((-17 - lu) / 20); o = np.tanh(o * g * 1.0 / .8) * .8 if np.abs(o * g).max() > .75 else o * g; save(o)
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", raw, "-b:a", "112k", "-map_metadata", "-1", f"{OUT}/{k+1}.mp3"], check=True)
    return {"ar": SONGS[k][1], "en": SONGS[k][2], "notes": [[round(float(s), 2), int(m), round(float(v), 2)] for s, m, v, _ in ev]}, round(t[-1], 1)
if __name__ == "__main__":
    T = sys.argv[1]; js = os.path.join(T, "oud.cjs"); open(js, "w", encoding="utf8").write(open(os.path.join(HERE, "../site/oud.js"), encoding="utf8").read())
    need = sorted({deep(int(m)) for f, *_ in SONGS for _, m, *_ in f()[0].ev})
    subprocess.run(["node", "-e", "const{pluck}=require(process.argv[1]),fs=require('fs');for(const m of JSON.parse(process.argv[2]))for(const[q,f]of[['h',1],['s',.45]])for(const i of[0,1,2])fs.writeFileSync(process.argv[3]+'/'+m+'-'+q+i+'.f32',Buffer.from(pluck(m,3.4,m*31+7+i*1013,f).buffer))", js, json.dumps(need), T], check=True)
    os.makedirs(OUT, exist_ok=True)
    with ProcessPoolExecutor(4) as x: done = list(x.map(render, [(k, T) for k in range(len(SONGS))]))
    json.dump([d for d, _ in done], open(f"{OUT}/notes.json", "w", encoding="utf8"), ensure_ascii=False, separators=(",", ":"))
    for (d, s), i in zip(done, range(1, 17)): print(i, d["en"], s, "s", len(d["notes"]), "notes", os.path.getsize(f"{OUT}/{i}.mp3") // 1024, "KB")
