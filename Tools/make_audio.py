"""Render the original PixelHunt score and game cues. Requires NumPy."""
from pathlib import Path
import wave
import numpy as np

OUT = Path(__file__).resolve().parents[1] / 'Unity3D/Assets/Burrow/Resources/Sound'
RATE = 32000
BEAT = .60
TAU = 2 * np.pi
random = np.random.default_rng(314)


def time(seconds):
    return np.arange(round(seconds * RATE)) / RATE


def hz(note):
    return 440 * 2 ** ((note - 69) / 12)


def envelope(t, attack, decay):
    return (1 - np.exp(-t / attack)) * np.exp(-t / decay) * np.clip((t[-1] - t) / .024, 0, 1)


def put(track, start, sound):
    # Wrap note releases and the little room echoes across the loop boundary.
    i = round(start * RATE) % len(track)
    n = min(len(sound), len(track) - i)
    track[i:i+n] += sound[:n]
    track[:len(sound)-n] += sound[n:]


def note(midi, length, voice):
    t = time(length)
    phase = TAU * hz(midi) * t
    if voice == 'bass':
        return envelope(t,.014,.37) * (np.sin(phase)+.38*np.sin(2*phase)+.11*np.sin(3*phase))
    if voice == 'string':
        return envelope(t,.004,.21) * (np.sin(phase)+.28*np.sin(2.006*phase)+
               .16*np.sin(3*phase)*np.exp(-t*17)+.26*np.sin(.997*phase))
    # Soft wooden bars and a brighter, slowly decaying bell share a tuned attack.
    bell = voice == 'bell'
    main = envelope(t,.005,.43 if bell else .20)
    return main*(np.sin(phase)+.17*np.sin(2.002*phase)) + envelope(t,.002,.16 if bell else .045)*(
        .28*np.sin((3.01 if bell else 4.04)*phase)+.09*np.sin(5.14*phase))


def save(name, signal, peak):
    signal = signal - signal.mean()
    signal *= peak / np.max(np.abs(signal))
    with wave.open(str(OUT/(name+'.wav')), 'wb') as w:
        w.setparams((1,2,RATE,0,'NONE','PCM'))
        w.writeframes(np.rint(signal*32767).astype('<i2').tobytes())
    print(name, round(len(signal)/RATE,3), 's, peak',peak,'RMS',round(np.mean(signal**2)**.5,4))


def maple_walk():
    # Sixteen bars in C. The last two answer the opening pickup.
    chords = {
        'C':(36,55,60,64), 'G':(43,55,59,62), 'a':(45,57,60,64),
        'F':(41,57,60,65), 'e':(40,55,59,64), 'd':(38,57,60,65),
    }
    # Each pair gives the eighth-note position and MIDI pitch. Leave space for
    # the player's delivery sounds, especially during the quieter middle phrase.
    melody = [
        [(0,76),(2,79),(3,81),(6,79)], [(1,74),(4,72)],
        [(0,69),(3,72),(4,76),(7,74)], [(2,72),(5,69)],
        [(0,76),(2,79),(3,81),(6,84)], [(1,83),(4,79)],
        [(0,77),(3,76),(5,74)], [(2,79),(7,71)],
        [(0,72),(4,69)], [(2,67),(5,72)],
        [(0,71),(3,74),(6,76)], [(2,72)],
        [(0,69),(2,72),(5,77)], [(0,76),(3,74),(6,79)],
        [(0,76),(2,72),(5,69)], [(0,74),(4,67),(7,72)],
    ]
    song = np.zeros(round(64*BEAT*RATE))
    for bar, chord in enumerate('CGaFCedGaFeadGCG'):
        bass,*triad = chords[chord]
        def at(eighth):
            return (4*bar+.5*eighth+(.045 if eighth%2 else 0))*BEAT
        put(song,at(0),.54*note(bass,1.16,'bass'))
        put(song,at(4),.35*note(bass+7 if bass<42 else bass-5,.88,'bass'))
        for step, strength in [(2,.115),(5,.085),(6,.075)]:
            if step==5 and bar%2==0: continue
            for j,pitch in enumerate(triad):
                put(song,at(step)+j*.016,strength*note(pitch,.61,'string'))
        for step,pitch in melody[bar]:
            put(song,at(step),(.32 if step%2 else .40)*note(pitch,1.1,'wood'))
            if bar in (3,7,11,15) and step==melody[bar][0][0]:
                put(song,at(step)+.015,.085*note(pitch+12,1.65,'bell'))
        for step in (1,3,5,7):
            t=time(.07)
            brush=np.diff(random.normal(size=len(t)+1))*envelope(t,.007,.016)
            put(song,at(step),(.013 if step==3 else .007)*brush)
    dry=song.copy()
    for delay, gain in [(.049,.06),(.085,.045),(.30,.08),(.45,.04)]:
        song += gain*np.roll(dry,round(delay*RATE))
    save('MapleWalk',np.tanh(song),.53)


def cues():
    # A quick rising suction pop when the enamel bead comes free.
    t=time(.145)
    pop=np.sin(TAU*(320*t+460*(t-.033*(1-np.exp(-t/.033)))))
    save('Lift',pop*envelope(t,.003,.030)+.24*note(84,.145,'wood'),.57)
    # A low wooden landing followed by a short pitched answer.
    t=time(.245)
    land=np.sin(TAU*(132*t+7*(1-np.exp(-t/.014))))*envelope(t,.0018,.038)
    put(land,.014,.68*note(72,.22,'wood'))
    put(land,.065,.37*note(79,.17,'wood'))
    save('Nest',land,.68)
    # Leave the first fraction of a beat to the final delivery.
    win=np.zeros(round(2.28*RATE))
    for start,pitch in [(.105,72),(.23,76),(.355,79),(.48,84),(.73,81),(.98,84)]:
        put(win,start,.55*note(pitch,1.24,'bell'))
        put(win,start,.31*note(pitch-12,.66,'wood'))
    for start, pitches in [(.105,[48,55,64]),(.48,[53,60,69]),(.98,[48,55,64,67])]:
        for j,pitch in enumerate(pitches):
            put(win,start+j*.012,.27*note(pitch,.99,'string'))
    save('Postcard',win,.85)


if __name__ == '__main__':
    OUT.mkdir(parents=True,exist_ok=True)
    maple_walk()
    cues()
