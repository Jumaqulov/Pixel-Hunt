"""Compare complete browser runs captured by time-berry.cjs, with no extrapolation."""
import argparse
import json
import math
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument('directory', type=Path)
folder = parser.parse_args().directory


def measure(name, cap, speed):
    def read(suffix):
        return json.loads((folder / f'{name}-{suffix}.json').read_text())

    summary, trips, end = map(read, ['summary', 'trips', 'complete'])
    assert summary['speed'] == 2 and summary['order'] == '0..69' and not summary['errors']
    assert end['fast'] and end['collection'] == (15 if name == 'old' else 63)
    assert not end['cards'] and not end['trips']
    assert sorted(end['delivered']) == list(range(1584))
    assert sorted(map(int, trips['times'])) == list(range(1584))
    assert max(map(int, trips['cap'])) == cap
    ms = trips['finish'] - trips['start']
    assert ms == summary['ms']
    # World-space portal -> tunnel -> first grid point, then cardinal steps.
    approach = math.hypot(.5, .13) + math.hypot(.1175, .2625, .071)
    lengths = [approach + (n-1)*.235 for _, n in trips['times'].values()]
    trips_sec = [2*length/speed for length in lengths]
    print(name, summary['browser'], f'{ms/1000:.3f}s',
          f"at cap ~{100*trips['cap'][str(cap)]/ms:.1f}%",
          f"launch span {max(t for t,_ in trips['times'].values())/1000:.2f}s",
          f'mean/max round trip at 1x {sum(trips_sec)/len(trips_sec):.2f}/{max(trips_sec):.2f}s')
    return ms


old, new = measure('old', 12, 1.55), measure('new', 24, 2.10)
print(f'Saved {(old-new)/1000:.2f}s ({100*(1-new/old):.1f}%), speed ratio {old/new:.2f}')
