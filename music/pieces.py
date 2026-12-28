"""Seventeen pieces for one oud: old melodies the whole world knows and nobody owns. Every setting here is new
(melody only: no lyrics, no one's arrangement, no recording). Checked against public-domain scores (Mutopia, Wikipedia).
Lamma bada: muwashshah, author unknown, sometimes credited to al-Maslub (19th century). Tal'at ya mahla nourha: Sayed Darwish, 1892-1923.
Uskudar: anonymous Ottoman-era tune, written down by 1919. Not called "Ya banat Iskandaria", that Arabic version is newer.
Korobeiniki: Russian folk song (Tetris). Toreador: Bizet, 1875 (Five Nights at Freddy's). Turkish march: Mozart, 1780s.
Ave Maria: Schubert, 1825 (Hitman: Blood Money). Fur Elise: Beethoven, 1810. Mountain King: Grieg, 1875.
Moonlight: Beethoven, 1801 (Resident Evil). Carol of the Bells: the melody of Shchedryk, Leontovych, 1916; not the English words.
Sugar Plum Fairy: Tchaikovsky, 1892 (Tetris on the NES). Drunken sailor: sea shanty (Assassin's Creed Black Flag).
Blue Danube: Strauss, 1867 (Elite, while docking). Toccata: Bach. Clair de lune: Debussy, 1905 (The Evil Within).
Twinkle, twinkle: French tune, 18th century (Dead Space).
The site shows only the names of the melodies, never the games. The ten older original pieces are kept in originals.py.
2026-12-28: five that are heard in games took the place of Turkish march, Fur Elise, Mountain King, Carol of the Bells and Toccata (kept below, unused):
Kalinka: Larionov, 1860 (Tetris). Minuet: Bach, French Suite 3 (Tetris on the Game Boy, music C). Wayfaring stranger: American folk (The Last of Us Part II, credits).
Parting glass: Scottish/Irish song (Black Flag, ending). Raindrop: Chopin, op. 28 no. 15 (the Halo 3 "Believe" advert).
Run: python music/pieces.py <temp folder>. Writes site/music/1.mp3..17.mp3 and site/music/notes.json (names, and when each string moves)."""
import re, sys, os, json, subprocess, wave, numpy as np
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
def tri(*m): return [(x, 1/3) for x in m]
def drum(p, b, hits, v):
    for t, w, tap in hits: p.kn.append((p.at(b + t), w * v, tap))
def low(p, b, bar, v=.42, least=1):   # the same tune an octave down, the way an oud thickens a line
    for m, d in bar: m and d >= least and p.n(b + .02, m - 12, v, .004); b += d
def toreador():
    F,C7,G7,C,Am,E,Gm = (41,57,60,65),(48,58,60,64),(43,59,62,65),(48,55,60,64),(45,57,60,64),(40,56,59,64),(43,58,62,65)
    M = bars(4, [(72,2),(74,1.5),(72,.5)], [(69,2),(69,2)], [(69,1.5),(67,.5),(69,1.5),(70,.5)], [(69,4)], [(70,2),(67,1.5),(72,.5)], [(69,4)], [(65,2),(62,1.5),(67,.5)], [(60,4)], [(67,4)], e(67,74,72,70), e(69,67,69,70), [(69,4)], [(64,2),(69,2)], [(69,2),(68,1.5),(71,.5)], [(76,4)], [(76,4)], [(76,1)] + tri(74,76,74) + e(72,74), [(67,1),(69,1),(70,2)], [(70,1)] + tri(69,70,69) + e(65,74), [(72,4)], [(0,1)] + tri(65,67,65) + e(60,70), [(69,1),(67,1),(65,2)])
    H = [F,F,F,F,C7,F,G7,C,C7,C7,F,F,Am,E,Am,Am,C,Gm,F,C7,C7,F]; march = ((0,.9,0),(1,.4,1),(1.5,.35,1),(2,.75,0),(3,.55,1)); p = Piece(.29, 21); b = 0
    p.at = lambda x: .06 + (x * .46 if x < 36 else 36 * .46 + (x - 36) * .285 + max(0, x - 208) ** 1.4 * .05)
    for bar, c in zip(M[:8], H):   # first like a music box in an empty room
        p.n(b, c[0], .4); p.n(b + 2, c[2], .2); p.sing(b, bar, .62, False); b += 4
    p.n(b, 41, .5); p.n(b + 1, 47, .45); p.n(b + 2, 53, .4); b += 4
    for r in range(2):
        for bar, c in zip(M, H):
            back(p, b, [(0,c)], 4, [(0,0,1),(1,2,.5),(1.5,3,.4),(2,0,.75),(3,1,.5),(3.5,2,.4)], .42); p.sing(b, bar, .95, True, 4); drum(p, b, march, .6 + .25 * r)
            if r: low(p, b, bar)
            b += 4
            if r and b >= 208: break
        if r: break
    p.roll(b, (41,48,53,57,60,65), .95, .05); return p, dict(dark=6000, drive=1.8)
def turkish():
    Am,Em,B7,C,G,Dm,E = (45,57,60,64),(40,55,59,64),(47,57,63,66),(48,55,60,64),(43,55,59,62),(50,57,62,65),(40,56,59,64); up = h(71,69,68,69)
    A = bars(4, [(72,2)] + h(74,72,71,72), [(76,2)] + h(77,76,75,76), h(83,81,80,81,83,81,80,81), [(84,2),(81,1),(84,1)], e(83,81,79,81), e(83,81,79,81), e(83,81,79,78)); AH = [Am,Am,Am,Am,Em,Em,B7]
    B = bars(4, [(76,2),(76,1),(77,1)], [(79,1),(79,1)] + h(81,79,77,76), [(74,2),(76,1),(77,1)], [(79,1),(79,1)] + h(81,79,77,76), [(74,2),(72,1),(74,1)], [(76,1),(76,1)] + h(77,76,74,72), [(71,2),(72,1),(74,1)], [(76,1),(76,1)] + h(77,76,74,72), [(71,2)] + up); BH = [Em,C,G,C,G,Am,E,Am,E]
    Z = A[:3] + bars(4, [(84,2),(81,1),(83,1)], e(84,83,81,80), e(81,76,77,74), [(72,2),(71,1.5),(69,.5)], [(69,4)]); ZH = [Am,Am,Am,Am,Am,Dm,E,Am]
    p = Piece(.25, 22); p.end = 150; b = 4; beat = ((0,.95,0),(1,.5,1),(1.5,.4,1),(2,.8,0),(2.5,.35,1),(3,.55,1)); pat = [(0,0,1),(1,2,.55),(2,1,.6),(3,3,.5)]
    p.roll(0, (45,52,57), .7, .05); p.sing(2, up, .8, False)
    def go(M, H, v, k, oct):
        nonlocal b
        for bar, c in zip(M, H):
            back(p, b, [(0,c)], 4, pat, .44); p.sing(b, bar, v, False, 99); k and drum(p, b, beat, k); oct and low(p, b, bar, .4); b += 4
    turn = bars(4, [(76,2)] + up)
    go(A + turn, AH + [Em], .85, 0, 0); go(A, AH, .92, .5, 0); go(B, BH, .92, .65, 0); go(Z[:-1], ZH, .95, .75, 1)
    go([[(69,2)] + up], [Am], .95, .8, 1); go(Z, ZH, 1, .9, 1)
    p.roll(b, (45,52,57,60,64,69), 1, .04); return p, dict(dark=6400, drive=1.9)
def avemaria():
    Bb,Gm,F7,C7,A7,G7,Cm,F,Bbm = (46,58,62,65),(43,58,62,67),(41,57,60,63),(48,58,60,64),(45,57,61,64),(43,59,62,65),(48,55,60,63),(41,57,60,65),(46,58,61,65)
    M = bars(8, [(70,3),(69,.5),(70,.5),(74,3.5),(72,.5)], [(70,2),(0,2),(72,2)] + h(70,69,67,69), [(70,2),(0,1),(74,1),(74,1.5),(72,.25),(70,.25)] + h(69,67,74,76), [(74,2),(73,1.5),(69,.5),(72,1.5),(70,.5)] + tri(69,72,74,75,72,69), [(70,3),(74,.5),(72,.5),(72,1.5),(69,.5)] + tri(67,71,74,77,74,71), [(72,7/3)] + tri(67,69,70,69,67) + [(65,2),(0,1),(65,1)],
        [(72,1.5),(72,.5),(72,.75),(71,.25),(72,.75),(74,.25),(72,.75),(74,.25),(70,1),(0,1),(70,1)], [(72,1.5),(72,.5)] + tri(72,71,72,75,74,72) + [(70,2),(0,1),(70,1)], [(72,1.5),(72,.5),(74,.75),(74,.25)] + tri(74,72,74) + [(75,1),(75,1),(0,1.5),(67,.5)], [(72,1.5),(72,.5)] + tri(70,69,70,73,72,70) + [(72,3),(0,1)], [(70,3),(69,.5),(70,.5),(74,3.5),(72,.5)], [(70,8)])
    H = [[(0,Bb),(4,Gm)], [(0,Bb),(4,F7)], [(0,Bb),(3,Gm),(6,C7)], [(0,A7),(4,F7)], [(0,Bb),(4,F7),(6,G7)], [(0,Cm),(4,F)], [(0,F7),(5,Bb)], [(0,F7),(4,Bb)], [(0,F7),(2,Bb),(4,Cm)], [(0,F7),(2,Bbm),(4,F7)], [(0,Bb),(4,F7)], [(0,Bb)]]
    p = Piece(.41, 23); p.end = 104; wave = [(t * 2 / 3, (0,1,2,3,2,1)[t % 6], (1,.55,.6,.7,.55,.5)[t % 6]) for t in range(12)]; b = 0
    for c in (Bb, F7): back(p, b, [(0,c)], 8, wave, .42); b += 8
    for bar, c in zip(M, H): back(p, b, c, 8, wave, .3); p.sing(b, bar, .95, True, 3); b += 8
    p.roll(b, (46,53,58,62,65,70), .6, .13); return p, dict(dark=4900, drive=1.5)
def elise():
    Am,E,C,G = (45,52,57),(40,52,56),(48,55,60),(43,55,59); top, p = e(76,75,76,71,74,72), Piece(.158, 24); p.end = 300
    A = bars(6, top, [(69,3),(60,1),(64,1),(69,1)], [(71,3),(64,1),(68,1),(71,1)], [(72,3),(64,1),(76,1),(75,1)], top, [(69,3),(60,1),(64,1),(69,1)], [(71,3),(64,1),(72,1),(71,1)]); AH = [0,Am,E,Am,0,Am,E]
    B = bars(6, [(69,3),(71,1),(72,1),(74,1)], [(76,3),(67,1),(77,1),(76,1)], [(74,3),(65,1),(76,1),(74,1)], [(72,3),(64,1),(74,1),(72,1)], [(71,3),(64,1),(76,2)], [(76,1),(75,1),(76,1),(75,1),(76,1),(75,1)]); BH = [Am,C,G,Am,E,0]
    X = bars(6, [(76,2),(77,1),(80,1),(77,1),(76,1)], [(74,2),(76,1),(77,1),(76,1),(74,1)], [(72,2),(74,1),(76,1),(74,1),(72,1)], [(71,3),(68,1),(71,1),(74,1)], [(76,2),(77,1),(80,1),(81,1),(80,1)], [(77,2),(76,1),(74,1),(72,1),(74,1)], [(72,2),(71,1),(69,1),(68,1),(69,1)], [(71,3),(64,1),(76,1),(75,1)]); XH = [E,G,Am,E,E,G,Am,E]   # the oud answers in hijaz
    b = 4; p.sing(2, e(76,75), .6, False); b = 4
    def go(M, H, v, k=0):
        nonlocal b
        for bar, c in zip(M, H):
            if c:
                for i, m in enumerate(c): p.n(b + i, m, .4 * v * (1.2 if not i else 1), .005)
                k and [p.n(b + 3 + i, m, .28 * v, .005) for i, m in enumerate(c)]
            p.sing(b, bar, v * .9, bool(k), 99); k and drum(p, b, ((0,.9,0),(2,.45,1),(3,.6,0),(4,.35,1),(5,.45,1)), k); b += 6
    go(A, AH, .75); go(B, BH, .85); go(A, AH, .85); go([[(69,3),(68,1),(71,1),(74,1)]], [Am], .9, .5); go(X, XH, 1, .75); go(X[4:], XH[4:], 1, .85); go(A, AH, 1, .7); go(B, BH, 1, .8); go(A, AH, .85)
    p.end = b - 8; p.n(b, 69, .7); p.roll(b, (45,52,57), .5, .1); return p, dict(dark=5400, drive=1.6)
def mountain():
    A = bars(8, e(59,61,62,64,66,62) + [(66,2)], [(65,1),(61,1),(65,2),(64,1),(60,1),(64,2)], e(59,61,62,64,66,62,66,71), e(69,66,62,66) + [(69,4)]); Q = bars(8, e(66,68,70,71,73,70) + [(73,2)], [(74,1),(70,1),(74,2),(73,1),(70,1),(73,2)], e(66,68,70,71,73,70) + [(73,2)], [(74,1),(70,1),(74,2),(73,4)])
    Bm, D, Fs = (47,54), (50,57), (42,54); p = Piece(.3, 25); n = 7 * 32; k = np.log(.108 / .33) / n; p.at = lambda x: .06 + .33 * (np.exp(k * min(x, n)) - 1) / k + max(0, x - n) * .16; b = 0   # it starts on tiptoe and ends running
    for r, (M, o) in enumerate(((A,0),(A,0),(Q,0),(A,0),(A,12),(Q,0),(A,12))):
        for i, bar in enumerate(M):
            c = Fs if M is Q else D if i == 3 else Bm; v = .42 + .085 * r
            for t in range(4): p.n(b + 2 * t, c[t % 2], v * (.8 if t % 2 else 1), .004); r > 3 and p.n(b + 2 * t + 1, c[1] + 5, v * .45, .004)
            p.sing(b, [(m + o, d) for m, d in bar], v * 1.05, False, 99); o and low(p, b, [(m + o, d) for m, d in bar], v * .5)
            r and drum(p, b, ((0,.9,0),(2,.4,1),(4,.7,0),(6,.5,1)) if r < 4 else ((0,1,0),(1,.4,1),(2,.6,1),(3,.4,1),(4,.9,0),(5,.4,1),(6,.65,1),(7,.45,1)), .3 + .09 * r); b += 8
    for t in (0, 4, 8, 9, 10, 11): p.roll(b + t, (47,54,59,62,66,71), .95, .012); drum(p, b + t, ((0,1,0),), .9)
    p.roll(b + 14, (35,47,54,59,62,66,71), 1, .03); return p, dict(dark=6200, drive=2)
def sugarplum():
    Em,G,A7,Am,B7 = (40,55,59,64),(43,55,59,62),(45,55,61,64),(45,57,60,64),(47,57,63,66); p = Piece(.3, 26); p.end = 150
    M = bars(4, [(0,1),(79,.5),(76,.5),(79,1),(78,1)], [(75,1),(76,1),(74,.5),(74,.5),(74,1)], [(73,.5),(73,.5),(73,1),(72,.5),(72,.5),(72,1)], [(71,.5),(76,.5),(72,.5),(76,.5),(71,2)], [(0,1),(67,.5),(64,.5),(67,1),(66,1)], [(72,1),(71,1),(79,.5),(79,.5),(79,1)], [(78,.5),(78,.5),(78,1),(76,.5),(76,.5),(76,1)], [(75,.5),(78,.5),(76,.5),(78,.5),(75,2)]); H = [[(0,Em)],[(0,Em),(2,G)],[(0,A7),(2,Am)],[(0,B7)],[(0,Em)],[(0,Am),(2,Em)],[(0,A7),(2,Am)],[(0,B7)]]
    X = bars(4, [(71,1.5),(72,.5),(75,1),(76,1)], [(78,.5),(76,.5),(75,.5),(76,.5),(72,1),(71,1)], [(76,1),(79,.5),(78,.5),(76,1),(75,1)], [(72,.5),(75,.5),(72,.5),(71,.5),(71,2)]); XH = [[(0,B7)],[(0,Em),(2,Am)],[(0,Em),(2,B7)],[(0,Am),(2,B7)]]
    tip = [(0,0,1),(1,2,.6),(1,3,.5),(2,1,.7),(3,2,.6),(3,3,.5)]; b = 0
    def go(M, H, v, k):
        nonlocal b
        for bar, c in zip(M, H): back(p, b, c, 4, tip, .42); bar and p.sing(b, bar, v, False, 99); k and drum(p, b, ((0,.7,0),(1,.4,1),(2,.5,0),(2.5,.3,1),(3,.45,1)), k); b += 4
    go([0] * 2, [[(0,Em)]] * 2, 0, 0); go(M, H, .8, 0); go(M, H, .92, .5); go(X * 2, XH * 2, .95, .8); go(M[:4], H, .85, .4); go(M[4:7], H[4:], .85, .3); go([[(75,1),(78,1),(75,1),(71,1)]], [[(0,B7)]], .8, 0)
    p.end = b - 6; p.n(b, 76, .6); p.roll(b, (40,55,59,64), .5, .08); return p, dict(dark=6400, drive=1.5)
def danube():
    C,G,G2,Cq,Fm,Dm = (48,55,60,64),(50,55,59,65),(43,55,59,65),(52,55,60,67),(53,57,60,65),(50,57,62,65); b = 0; p = Piece(.36, 27); p.end = 186
    def bed(c, v, k): p.n(b, c[0], v); [p.n(b + t, m, v * .52, .005) for t in (1, 2) for m in c[2:]]; k and drum(p, b, ((0,.8,0),(1,.35,1),(2,.4,1)), k)
    call = [((60,64,67),67,(76,79),(72,76),60,(C,)*4),((60,64,67),67,(77,79),(71,77),59,(C,C,G,G)),((59,62,69),69,(77,81),(71,77),59,(G,)*4),((59,62,69),69,(76,81),(72,76),60,(G,G,C,C)),((60,64,67),72,(79,84),(76,79),60,(C,C,Cq,Cq)),((60,64,67),72,(81,84),(77,81),62,(Cq,Cq,Fm,Dm))]
    tail = bars(3, e(62,65,69), [(69,3)], e(69,66,67), [(76,3)], e(76,72,64), [(64,2),(62,1)], [(69,2),(67,1)], [(60,1.5),(72,.5),(72,1)]); TH = [Dm,G2,G2,C,Cq,Fm,G2,C]
    for r in range(2):
        k = .6 * r; v = .8 + .15 * r; bed(C, .4, k); p.n(b + 2, 60, .6); b += 3
        for up, hold, a1, a2, nxt, hs in call:
            for i, m in enumerate(up): p.n(b + i, m, v * (.75 + .1 * i), .005, b + i + 1.1)
            p.n(b + 3, hold, v); r and p.trem(b + 3, 2, hold, v * .5)
            for t, a, w in ((5,a1,.5),(6,a1,.62),(8,a2,.45),(9,a2,.55)): [p.n(b + t, m, v * w, .004, b + t + .8) for m in a]
            for i, c in enumerate(hs): bed(c, .36 + .08 * r, k); b += 3
            p.n(b - 1, nxt, v * .65)
        for bar, c in zip(tail, TH): bed(c, .4 + .08 * r, k); p.sing(b, bar, v, True, 3); b += 3
    p.roll(b, (48,55,60,64,67,72), .85, .06); return p, dict(dark=5600, drive=1.6)
def bells():
    a, c = [(70,2),(69,1),(70,1),(67,2)], [(74,2),(72,1),(74,1),(70,2)]; run = bars(6, e(62,64,66,67,69,70), [(72,1),(74,1),(72,2),(70,2)]); fall = bars(6, [(79,2),(79,1),(79,1),(77,1),(75,1)], [(74,2),(74,1),(74,1),(72,1),(70,1)], [(72,2),(72,1),(72,1),(74,1),(72,1)], [(67,2),(67,1),(67,1),(67,2)])
    p = Piece(.172, 28); b = 0; walk = (55,53,51,50)
    def go(M, v, bass=0, k=0, oct=0):
        nonlocal b
        for i, bar in enumerate(M):
            if bass: p.n(b, bass[i % len(bass)], v * .7); p.n(b + 2, bass[i % len(bass)] + 7, v * .3); p.n(b + 4, bass[i % len(bass)] + 12, v * .3)
            p.sing(b, bar, v, False, 99); oct and low(p, b, bar, v * .45); k and drum(p, b, ((0,.95,0),(2,.45,1),(3,.35,1),(4,.6,1)) if i % 2 else ((0,.95,0),(2,.45,1),(4,.7,0),(5,.4,1)), k); b += 6
    go([a] * 4, .5); go([a] * 8, .66, walk); go([c] * 4, .85, walk, .5); go(fall, .95, (51,55,53,50), .7, 1); go(run * 2, .9, (50,50), .75); go([a] * 4, .9, walk, .8, 1); go([c] * 4, 1, walk, .9, 1); go(fall, 1, (51,55,53,50), .95, 1); go(run * 2, .95, (50,50), .9, 1); go([a] * 4, .75, walk, .4); go([a] * 3, .45)
    p.end = b; p.sing(b, [(74,2),(72,1),(74,1),(67,4)], .5, False); p.roll(b + 4, (43,50,55,58,62,67), .5, .1); return p, dict(dark=6000, drive=1.7)
def clair():
    Db,dim,DbF,Ab7,Ebm,Bbm = (49,56,61,65),(48,57,63,66),(53,61,65,68),(44,60,63,66),(51,58,61,66),(46,58,61,65); p = Piece(.37, 29); p.end = 118; b = 0
    M = [[(0,1),(68,1),(80,4),(77,3)], [(0,1),(75,1),(77,1),(75,6)], [(0,1),(73,1),(75,1),(73,1.5),(77,3),(73,1.5)], [(0,1),(72,1),(73,1),(72,6)], [(0,1)] + e(70,72,70,75,70,68,70,68), [(0,1),(66,1),(68,1),(66,3),(65,3)], [(0,1)] + e(65,66,65,70,65,63,65,63), [(0,1),(61,1),(63,1),(61,3),(60,3)]]; bars(9, *M)
    third = {80:77, 77:73, 75:72, 73:70, 72:68, 68:65}; H = [[(0,Db)],[(0,dim)],[(0,DbF)],[(0,Ab7)],[(0,Ebm)],[(0,Ab7),(6,Db)],[(0,Bbm)],[(0,Ab7)]]
    def go(M, H, v, full):
        nonlocal b
        for bar, c in zip(M, H):
            back(p, b, c, 9, [(0,0,1.1),(1,1,.6),(2,2,.6),(4,3,.5),(5,2,.45),(7,1,.45),(8,2,.4)] if full else [(0,0,1),(2,2,.5),(6,1,.45)], .34 + .06 * full); t = b
            for m, d in bar: m in third and M[0][2][0] == 80 and d > .9 and b < 200 and p.n(t + .04, third[m], v * .42, .003); t += d
            p.sing(b, bar, v, True, 6); b += 9
    go(M, H, .72, 0); go(M[:4], H, .92, 1)
    end = bars(9, [(0,1),(73,1),(75,1),(77,3),(80,3)], [(82,3),(80,3),(77,3)], [(75,3),(72,3),(75,3)]); go(end, [[(0,Bbm)],[(0,(42,58,61,66)),(6,DbF)],[(0,Ab7)]], .85, 1)
    p.end = b - 6; p.n(b, 73, .6); p.roll(b, (49,56,61,65,68), .5, .14); return p, dict(dark=5000, drive=1.4)
def toccata():
    p = Piece(.5, 30); b = 0
    def shout(b, o, tail):   # the famous opening, bare, then left hanging
        for x in (0, -12): p.n(b, 81 + o + x, .95); p.n(b + .16, 79 + o + x, .6); p.n(b + .32, 81 + o + x, 1)
        t = b + 2.3
        for m, d in tail:
            for x in (0, -12): p.n(t, m + o + x, .9 if d > .3 else .75, .003, t + max(d, .3))
            t += d
    shout(0, 0, [(79,.22),(77,.22),(76,.22),(74,.22),(73,.55),(74,1.6)]); shout(6.2, -12, [(76,.4),(77,.4),(73,.4),(74,1.4)]); shout(12, -12, [(79,.22),(77,.22),(76,.22),(74,.22),(73,.55),(74,1.6)])
    b = 18
    for i, m in enumerate((38,49,52,55,58,61,64)): p.n(b + i * .34, m, .7 + .03 * i)
    p.roll(b + 4, (38,50,54,57,62), .9, .05); f = 26; q = .27; A,Dm,Gm,Bb,C7 = (45,57,61,64),(50,57,62,65),(43,58,62,67),(46,58,62,65),(48,58,60,64)
    line = [[(67,65),(64,62)],[(61,62),(64,65)],[(67,65),(64,62)],[(61,64),(62,62)]]; S1 = [67,65,64,62,61,62,64,65]; S2 = [70,69,67,65,64,65,67,69]; S3 = [67,65,64,62,61,64,62,62]
    def fugue(notes, ped, chords, v, k):   # Bach's zigzag: the tune runs under one repeated note
        nonlocal f
        for i, m in enumerate(notes): p.n(f + i * 2 * q, ped, v * .5, .003); p.n(f + (i * 2 + 1) * q, m, v, .003)
        for i, c in enumerate(chords): w = len(notes) * 2 * q / len(chords); p.n(f + i * w, c[0], v * .75); drum(p, f + i * w, ((0,.9,0),(w * .375,.45,1),(w * .5,.6,0),(w * .75,.5,1)), k)
        f += len(notes) * 2 * q
    for r in range(2):
        fugue(S1, 69, (Dm, A), .75 + .1 * r, .55 * r); fugue(S3, 69, (Dm, A), .75 + .1 * r, .55 * r); fugue(S2, 74, (Gm, C7), .8 + .1 * r, .65); fugue(S1, 69, (Bb, A), .85 + .1 * r, .7)
    for i, m in enumerate((73,70,69,67,65,64,62,61)): p.n(f + i * q * 2, m, .95); p.n(f + i * q * 2, m - 12, .6)
    f += 16 * q; p.roll(f, (45,52,57,61,64,69), .95, .05); p.roll(f + 2.6, (38,45,50,57,62,65), 1, .06); return p, dict(dark=6200, drive=2)
def twinkle():
    D,G,A,Dm,Gm,Eb = (50,57,62,66),(43,59,62,67),(45,57,61,64),(50,57,62,65),(43,58,62,67),(51,58,63,67); p = Piece(.56, 31); p.end = 84; b = 0
    A1 = bars(4, e(62,62,69,69), [(71,1),(71,1),(69,2)], e(67,67,66,66), [(64,1),(64,1),(62,2)]); B1 = bars(4, e(69,69,67,67), [(66,1),(66,1),(64,2)]); A2 = bars(4, e(62,62,69,69), [(70,1),(70,1),(69,2)], e(67,67,65,65), [(63,1),(63,1),(62,2)]); B2 = bars(4, e(69,69,67,67), [(65,1),(65,1),(64,2)], e(69,69,67,67), [(66,1),(66,1),(63,2)])
    for bar in A1: p.sing(b, [(m + 12, d) for m, d in bar], .55, False); b += 4   # a child's toy, alone
    for bar, c in zip(B1, (D, A)): p.sing(b, [(m + 12, d) for m, d in bar], .55, False); p.n(b, c[0], .35); b += 4
    for i, (bar, c) in enumerate(zip(A2 + B2 + A2, (Dm,Gm,Gm,Eb,Dm,A,Gm,Eb,Dm,Gm,Gm,Eb))):   # then something else in the room
        k = i / 11
        for t, w, j in ((0,1,0),(.5,.5,1),(1,.45,2),(1.5,.4,3),(2,.7,0),(2.5,.45,2),(3,.4,3),(3.5,.45,1)): p.n(b + t, c[j], (.3 + .12 * k) * w, .005)
        p.sing(b, bar, .75 + .2 * k, True, 2); i > 3 and drum(p, b, ((0,.9,0),(1.5,.35,1),(2,.6,0),(3,.4,1),(3.5,.35,1)), .4 + .4 * k); i > 7 and p.sing(b + .02, [(m + 12, d) for m, d in bar], .35, False); b += 4
    for i, m in enumerate((74,74,81,81,82,82)): p.n(b + i + max(0, i - 3) * .25, m, .5 - .04 * i)
    p.n(b + 7.5, 81, .28); p.roll(b + 9, (38,45,51,57), .45, .16); return p, dict(dark=5200, drive=1.6)
def ly(start, text, up=0):   # reads LilyPond's relative notes (English names); lengths in eighths
    out, step, octv, ln = [], "cdefgab".index(start[0]), 4 + start.count("'") - 1 - start.count(","), 1
    for n, acc, q, num, dot in re.findall(r"([a-gr])(ff|ss|[fs])?([',]*)(\d*)(\.*)", text):
        if num: ln = 8 / int(num) * (1.5 if dot else 1)
        if n == "r": out.append((0, ln)); continue
        i = "cdefgab".index(n); octv += (i - step < -3) - (i - step > 3) + q.count("'") - q.count(","); step = i
        out.append((12 * (octv + 1) + (0,2,4,5,7,9,11)[i] + {"":0,"f":-1,"s":1,"ff":-2,"ss":2}[acc] + up, ln))
    return out
def menuet():   # Bach, French Suite 3, both hands as written, a fourth lower
    A = ly("c''", "d8 fs b fs cs fs d fs b, fs' as, fs' b, fs' b fs cs fs d fs b, fs' as, fs' d fs d b g' e cs e cs a fs' d b fs' e d cs b as fs as cs fs e d fs b fs cs fs d fs b, fs' as, fs' b, fs' b fs cs fs d fs b, fs' as, fs' d fs d b g' e cs e cs a a' e fs a fs d a cs d2.", -5)
    a = ly("c'", "b4 b, as' b d fs d b as b d, fs b, b' e, a, a' d, g, g' e fs8 g fs e d cs b4 b' as b d fs d b as b d, fs b, b' e, a, a' cs, d fs a d, a d,", -5)
    B = ly("c'''", "a8 g fs e d cs d e fs d e g fs g a4 cs, d fs e fs b gs b,8 cs d4 cs b8 a gs fs gs es fs2. a4. b16 c b4 a8 g a fs g e b'4. cs16 d cs4 b8 as b gs as fs e' cs fs, cs' e fs g cs, fs cs e cs d b fs b d b fs' b, e b d b cs b d b e b fs' b, g' b, e b fs'4 e8 d cs d b2.", -5)
    b_ = ly("c", "fs8 a d a cs a fs a d, a' cs, a' d, a' d a cs a fs a d, a' cs, a' d, fs d b b' gs es gs es cs gs' es fs4 cs' cs, fs8 a cs a e a ds, fs b, fs' ds fs e4 b e, es'8 gs cs, gs' es gs fs4 cs fs, as cs fs as fs as b, d fs b cs d e fs g d e cs d e fs b, fs b,", -5)
    assert [sum(d for _, d in x) for x in (A, a, B, b_)] == [96, 96, 120, 120], [sum(d for _, d in x) for x in (A, a, B, b_)]
    p = Piece(.2, 31); p.end = 424; b = 0
    for r, (hi, lo, n) in enumerate(((A,a,16),(B,b_,20),(A,a,16),(B,b_,20))):
        p.sing(b, hi, (.8,.85,.95,.95)[r], False); t = b
        for m, d in lo: p.n(t, m, .62 + .08 * (r > 1), .004); r > 1 and d >= 2 and m >= 50 and p.n(t + .02, m - 12, .3, .004); t += d
        if r: [drum(p, b + 6 * i, ((0,.9,0),(2,.45,1),(3,.3,1),(4,.6,1),(5,.3,1)), (.4,.6,.75)[r - 1]) for i in range(n)]
        b += n * 6
    p.roll(b, (42,49,54,57,61,66), .8, .05); return p, dict(dark=6000, drive=1.7)
def kalinka():   # the chorus runs faster each time, the slow song sits between
    Dm,A7,F,C7,Bb,G7 = (50,57,62,65),(45,57,61,64),(41,57,60,65),(48,58,60,64),(46,58,62,65),(43,59,62,65)
    K = bars(4, [(67,2)] + e(64,65), [(67,2)] + e(64,65), [(67,2)] + e(65,64), [(62,2)] + e(69,69), [(67,1.5),(65,.5)] + e(64,65), [(67,2)] + e(64,65), [(67,2)] + e(65,64), [(62,2),(69,2)]); KH = [A7,A7,A7,Dm,A7,A7,A7,Dm]
    V = bars(4, [(69,1),(72,1),(70,1)] + h(69,67), [(65,2),(60,2)], [(69,1),(72,1),(70,1)] + h(69,67), [(65,2),(60,2)], [(62,2)] + e(62,64), e(67,65,64,62), [(60,2),(60,2)], [(60,2),(72,2)],
        e(69,72,67,69), [(65,2),(60,2)], e(69,72,67,69), [(65,2),(60,2)], [(62,2)] + e(62,64), e(67,65,64,62), [(72,2),(70,2)], [(69,4)]); VH = [F,F,F,F,Bb,G7,C7,C7,F,F,F,F,Bb,G7,C7,A7]
    p = Piece(.2, 32); b = 2
    plan = [(K,KH,.8,1,.3,.22),(K,KH,.9,1,.22,.18),(V,VH,.95,0,.4,.4),(K,KH,.85,1,.3,.2),(K,KH,.92,1,.2,.165),(V[8:],VH[8:],.95,0,.4,.42),(K,KH,.85,1,.3,.2),(K,KH,.95,1,.2,.15),(K,KH,1,1,.15,.125)]
    X, Y = [0], [.34]
    for M, _, _, _, d0, d1 in plan:
        for i in range(len(M)): X.append(X[-1] + (2 if len(X) == 1 else 4)); Y.append(d0 + (d1 - d0) * i / len(M))
    Z = [0]
    for i in range(1, len(X)): Z.append(Z[-1] + (X[i] - X[i-1]) * Y[i-1])
    p.at = lambda q: .06 + (float(np.interp(q, X, Z)) if q <= X[-1] else Z[-1] + (q - X[-1]) * Y[-1])   # every part has its own speed
    def go(M, H, v, fast, d0, d1, last=False):
        nonlocal b
        for i, (bar, c) in enumerate(zip(M, H)):
            if fast: [p.n(b + t, c[k], v * w * .5, .004) for t, k, w in ((0,0,1),(1,2,.6),(2,1,.85),(3,3,.6))]; drum(p, b, ((0,1,0),(1,.5,1),(2,.8,0),(3,.6,1)), .85 * v)
            else: back(p, b, [(0,c)], 4, [(0,0,1),(.5,1,.5),(1,2,.6),(1.5,3,.6),(2,2,.55),(2.5,1,.45),(3,3,.55),(3.5,2,.45)], .42)
            line = bar[:-1] + [(0, 2)] if last and i == len(M) - 1 else bar
            p.sing(b, line, v, not fast, 99 if fast else 2); fast and v > .85 and low(p, b, line, .4, 2 if d1 < .15 else 1); b += 4
    p.n(0, 69, .8); p.trem(0, 2, 69, .5)
    for x in plan: go(*x, x is plan[-1])
    p.roll(b - 2, (38,50,57,62,65,69), 1, .02); return p, dict(dark=6200, drive=1.9)
def glass():
    Em,D,C,G,Bm,Am = (40,55,59,64),(50,57,62,66),(48,55,60,64),(43,55,59,62),(47,54,59,62),(45,57,60,64)
    M = bars(8, [(67,2),(64,2),(64,2),(62,1),(64,1)], [(67,1)] + h(69,67) + [(66,1),(67,1),(69,2),(67,1),(69,1)], [(71,2),(71,1.5),(72,.5)] + e(71,69,67,69), [(71,2),(62,2),(62,2),(71,1),(69,1)], [(67,3),(64,1),(64,1)] + h(66,64) + e(62,64), [(67,2),(67,2),(69,2),(67,1),(69,1)], [(71,3)] + e(76,74,71,69,71), [(67,2),(64,2),(64,2),(71,1),(72,1)],
        [(74,3)] + e(76,74,72) + h(72,71,69,67), [(71,2),(76,2),(76,2)] + h(79,78) + [(76,1)], [(74,1)] + h(76,74) + e(74,76,74,72) + [(71,1.5),(69,.5)], [(71,3),(64,1),(62,2),(71,1),(69,1)], [(67,2),(64,2),(64,1),(67,1)] + h(62,64) + [(66,1)], [(67,1)] + h(69,67) + e(66,67,69) + h(71,69) + e(67,69), [(71,3)] + e(76,74,71,69,66), [(67,2),(64,4),(0,2)])
    H = [[(0,Em)],[(0,C),(4,D)],[(0,G),(4,C)],[(0,G),(2,D)],[(0,Em)],[(0,C),(4,D)],[(0,Em),(4,Bm)],[(0,Em)],[(0,G),(4,D)],[(0,Em)],[(0,G),(4,C)],[(0,Em),(4,D)],[(0,Em)],[(0,C),(4,D)],[(0,Em),(4,Bm)],[(0,Em)]]
    p = Piece(.34, 33); p.end = 244; pat = [(0,0,1),(1,1,.45),(2,2,.55),(3,3,.45),(4,0,.75),(5,1,.45),(6,2,.55),(7,3,.4)]; p.sing(0, [(71,1.5),(69,.5)], .75); b = 2
    for r in (0, 1):   # one voice almost alone, then the whole table
        for i, (bar, c) in enumerate(zip(M, H)):
            if r == 0 and i == 15: bar = [(67,2),(64,4),(71,1.5),(69,.5)]
            if r == 0 and i < 8: [p.n(b + t, x[0], .5, .004) for t, x in c]; [p.n(b + t + .15, x[2], .28, .004) for t, x in c]
            else: back(p, b, c, 8, pat, .4 if r else .36)
            p.sing(b, bar, .95 if r else .85, True, 2 if r else 3); r and low(p, b, bar, .32, 2); r and drum(p, b, ((0,.7,0),(4,.55,0),(6,.35,1)), .55); b += 8
    p.roll(b, (40,52,55,59,64,67), .7, .12); return p, dict(dark=5200, drive=1.6)
def stranger():
    Em,Am,C,G,B7,D = (40,55,59,64),(45,57,60,64),(48,55,60,64),(43,55,59,62),(47,57,59,63),(50,57,62,66); w4 = 4/3
    V = [[(0,2),(64,2),(64,2),(71,2)], [(71,8)], [(0,2),(67,2),(69,2),(67,2)], [(64,8)], [(0,3),(64,1),(64,2),(71,2)], [(0,2),(69,6)], [(0,2),(64,2),(67,w4),(69,w4),(71,w4)], [(71,8)],
        [(0,1),(64,1),(64,3),(64,1),(71,2)], [(0,2),(71,6)], [(0,2),(67,2),(69,2),(67,2)], [(64,1),(62,2),(64,5)]]; E = [[(0,2),(64,2),(64,1),(71,3)], [(69,8)], [(0,2),(67,3),(64,2),(62,1)], [(64,8)]]
    X = [[(0,2),(71,2),(71,2),(74,2)], [(0,2),(76,6)], [(0,2),(76,2),(74,2),(71,2)], [(71,1),(69,1),(67,6)], [(0,2),(67,2),(67,2),(71,2)], [(71,8)], [(0,2),(67,2),(67,w4),(69,w4),(71,w4)], [(71,2),(71,1),(69,1),(71,4)]]
    M = bars(8, *(V + E + X + V[8:] + E)); H = [Em,Em,Em,Em,Em,Am,Am,Em, Em,Em,Em,Em,Am,Am,D,Em, Em,C,C,G,G,C,C,B7, Em,Em,Em,Em,Am,Am,D,Em]
    p = Piece(.24, 34); p.end = 270; flow = [(0,0,1),(1,1,.4),(2,2,.5),(3,3,.5),(4,1,.6),(5,2,.4),(6,3,.5),(7,2,.4)]; b = 0
    for c in (Em, Am, Em): back(p, b, [(0,c)], 8, flow, .5); b += 8
    for i, (bar, c) in enumerate(zip(M, H)):
        full = i >= 16; back(p, b, [(0,c)], 8, flow, .44 if full else .38); p.sing(b, bar, .98 if full else .9, True, 3); full and low(p, b, bar, .34, 2)
        i >= 8 and drum(p, b, ((0,.9,0),(3,.4,1),(4,.6,0),(6,.5,1)), .75 if full else .5); b += 8
    p.roll(b, (40,52,55,59,64,71), .7, .11); return p, dict(dark=4900, drive=1.8)
def raindrop():   # Chopin: one note keeps falling under the song
    Db,Gb,Ab,Abm,Bbm = (49,53,56),(54,58,56),(44,54,56),(44,51,56),(46,53,56)
    A = "f8. df16 af2 bf4 c2. df4 ef8. f16 gf2 f4 f4. ef8 df2 "; M = ly("f''", A + "f8. df16 af2 bf4 c2. df4 ef8. f16 gf2 f4 f4. ef8 df4 c8 df ef4 ef2 f4 gf8 f ef df f2 ef8 cf bf af bf4 bf8. cf16 af4 ef' df ff " + "f8. df16 af2 bf4 c2. df4 ef8. f16 gf2 f4 f4. ef8 df2 f8. df16 af2 bf4 c4 r2 bf'2 af4 gf c, f ef df bf af1")
    assert sum(d for _, d in M) == 8 * 21, sum(d for _, d in M) / 8
    H = [Db,Ab,Gb,Ab, Db,Ab,Gb,Db, Abm,Gb,Abm,Abm, Db,Ab,Gb,Ab, Db,Ab,None,None,Ab]; p = Piece(.36, 35); p.end = 152; b = 0
    for t in range(4): p.n(t, 56, .3 + .04 * t, .004)
    b = 4; p.sing(b, M, .92, True, 4)
    for i, c in enumerate(H):
        if c: p.n(b, c[0], .6, .004); [p.n(b + t, 56 if t % 2 else (c[1] if t in (2, 6) else 56), .27 + .05 * (t == 4) + .03 * (4 <= i < 12), .004) for t in range(1, 8 if i != 17 else 4)]
        b += 8
    for c in (Gb, Db): p.n(b, c[0], .5); [p.n(b + t, 56 if t % 2 else c[1], .27 - .015 * t, .004) for t in range(1, 8)]; b += 8
    p.roll(b, (49,56,61,65,68,73), .55, .15); return p, dict(dark=4800, drive=1.5)
SONGS = [(lamma,"لمّا بدا يتثنّى","Lamma bada"),(korobeiniki,"كوروبينيكي","Korobeiniki"),(toreador,"مصارع الثيران","Toreador"),(kalinka,"كالينكا","Kalinka"),(avemaria,"آفي ماريا","Ave Maria"),(nourha,"طلعت يا محلى نورها","Tal'at ya mahla nourha"),(raindrop,"قطرة المطر","Raindrop prelude"),(menuet,"مينويت باخ","Bach's minuet"),(moonlight,"سوناتا ضوء القمر","Moonlight Sonata"),(stranger,"الغريب المسافر","Wayfaring stranger"),(uskudar,"درب اسكودار","The road to Uskudar"),(sugarplum,"جنيّة السكّر","Sugar Plum Fairy"),(sailor,"أغنية البحّارة","Drunken sailor"),(danube,"الدانوب الأزرق","The Blue Danube"),(glass,"كأس الوداع","The parting glass"),(clair,"نور القمر","Clair de lune"),(twinkle,"نجمة صغيرة","Twinkle, twinkle")]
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
    with ProcessPoolExecutor(6) as x: done = list(x.map(render, [(k, T) for k in range(len(SONGS))]))
    json.dump([d for d, _ in done], open(f"{OUT}/notes.json", "w", encoding="utf8"), ensure_ascii=False, separators=(",", ":"))
    for (d, s), i in zip(done, range(1, len(SONGS) + 1)): print(i, d["en"], s, "s", len(d["notes"]), "notes", os.path.getsize(f"{OUT}/{i}.mp3") // 1024, "KB")
