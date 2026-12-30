"""Downloads short stock clips from Pixabay once and prepares them for the trailers.

Usage, from the project root:  python3 tools/fetch-clips.py
The API key is read from PIXABAY_API_KEY, or asked for without being shown.
Running it again only downloads what is still missing.
"""
import getpass
import hashlib
import json
import os
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.parse
import urllib.request
from pathlib import Path

API = "https://pixabay.com/api/videos/"
PROJECT = Path(__file__).resolve().parent.parent / "MovieShowcase"
CLIPS = PROJECT / "wwwroot" / "clips"
INDEX = PROJECT / "data" / "clips.json"
# Page addresses of videos that were looked at and thrown out.
REJECTED = Path(__file__).resolve().parent / "rejected-clips.txt"

# Pixabay asks to keep search results for a day instead of repeating requests.
CACHE = Path(tempfile.gettempdir()) / "movie-showcase-search"
DAY = 24 * 60 * 60

PER_MOOD = 13
SECONDS = 3
ATTEMPTS = 3
PAUSE = 2

# The mood names match the "mood" of the genres in data/locales.
QUERIES = {
    "action": ["car night", "running", "motorcycle", "helicopter"],
    "drama": ["rain window", "man walking", "woman sea", "lonely"],
    "comedy": ["friends", "funny dog", "party dancing", "children playing"],
    "horror": ["fog forest", "abandoned", "candle dark", "cemetery"],
    "scifi": ["neon city", "nebula", "technology", "planet space"],
    "romance": ["couple sunset", "couple beach", "wedding", "love"],
}


def search(key, query):
    params = {"q": query, "video_type": "film", "safesearch": "true", "per_page": 50}
    cached = CACHE / (hashlib.sha256(f"{API}|{query}".encode()).hexdigest() + ".json")
    if cached.exists() and time.time() - cached.stat().st_mtime < DAY:
        return json.loads(cached.read_text(encoding="utf-8"))

    # The key is part of the address, so the address is never printed.
    url = API + "?" + urllib.parse.urlencode({"key": key, **params})
    request = urllib.request.Request(url, headers={"User-Agent": "movie-showcase-clips/1.0"})
    try:
        with urllib.request.urlopen(request, timeout=30) as response:
            hits = json.load(response)["hits"]
    except urllib.error.HTTPError as error:
        sys.exit(f"Pixabay answered {error.code}. Check the API key or try again later.")
    except urllib.error.URLError as error:
        sys.exit(f"Could not reach Pixabay: {error.reason}")

    CACHE.mkdir(exist_ok=True)
    cached.write_text(json.dumps(hits), encoding="utf-8")
    return hits


def hd_link(video):
    """The smallest landscape file that is still at least 1280 pixels wide."""
    files = [f for f in video["videos"].values()
             if f["url"] and f["width"] >= 1280 and f["width"] > f["height"]]
    return min(files, key=lambda f: f["width"])["url"] if files else None


def convert(link, target):
    """Tries a few times: a download from the video host sometimes breaks off."""
    for attempt in range(ATTEMPTS):
        if attempt:
            time.sleep(PAUSE)
        if cut(link, target):
            return True
    target.unlink(missing_ok=True)
    return False


def cut(link, target):
    """Cuts a few seconds, crops to 720p, drops the sound."""
    result = subprocess.run([
        "ffmpeg", "-nostdin", "-loglevel", "error", "-y",
        "-rw_timeout", "30000000", "-ss", "0.5", "-i", link, "-t", str(SECONDS),
        "-vf", "scale=1280:720:force_original_aspect_ratio=increase,crop=1280:720,fps=25",
        "-c:v", "libx264", "-preset", "slow", "-crf", "28",
        "-maxrate", "2500k", "-bufsize", "2500k",
        "-pix_fmt", "yuv420p", "-movflags", "+faststart", "-an", str(target)],
        capture_output=True)
    if result.returncode != 0:
        return False
    probe = subprocess.run(
        ["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", str(target)],
        capture_output=True, text=True)
    try:
        return float(probe.stdout) >= SECONDS - 0.05
    except ValueError:  # "N/A": nothing usable was written
        return False


def main():
    key = os.environ.get("PIXABAY_API_KEY") or getpass.getpass("Pixabay API key (stays hidden): ")
    key = key.strip()
    if not key:
        sys.exit("No key given.")

    CLIPS.mkdir(parents=True, exist_ok=True)
    INDEX.parent.mkdir(parents=True, exist_ok=True)
    index = json.loads(INDEX.read_text(encoding="utf-8")) if INDEX.exists() else []

    rejected = set(REJECTED.read_text(encoding="utf-8").split()) if REJECTED.exists() else set()
    sources = {clip["source"] for clip in index} | rejected
    authors = {clip["author"] for clip in index}
    number = max((int(Path(clip["file"]).stem[1:]) for clip in index), default=0)

    for mood, queries in QUERIES.items():
        count = sum(mood in clip["moods"] for clip in index)
        share = -(-PER_MOOD // len(queries))

        # First an equal share from every query, then fill up from any of them.
        for limit in (share, PER_MOOD):
            for query in queries:
                if count >= PER_MOOD:
                    break
                taken = 0
                for video in search(key, query):
                    if count >= PER_MOOD or taken >= limit:
                        break
                    source, author = video["pageURL"], video["user"]
                    link = hd_link(video)
                    if source in sources or author in authors or video["duration"] < 4 or not link:
                        continue

                    name = f"c{number + 1:03}.mp4"
                    if not convert(link, CLIPS / name):
                        print(f"skipped, the download kept breaking: {source}")
                        continue

                    number += 1
                    count += 1
                    taken += 1
                    sources.add(source)
                    authors.add(author)
                    index.append({"file": f"clips/{name}", "moods": [mood],
                                  "author": author, "source": source})
                    INDEX.write_text(json.dumps(index, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
                    print(f"{name}  {mood:8} {query}")

    total = sum(path.stat().st_size for path in CLIPS.glob("*.mp4")) / 1_000_000
    print(f"\n{len(index)} clips, {total:.0f} MB")
    for mood in QUERIES:
        print(f"  {mood:8} {sum(mood in clip['moods'] for clip in index)}")


if __name__ == "__main__":
    main()
