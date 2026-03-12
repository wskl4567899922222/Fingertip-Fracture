import json
import os


def already_wrapped(data):
    return isinstance(data, dict) and list(data.keys()) == ["root"]


def read_json_with_encodings(path, encodings=None):
    if encodings is None:
        encodings = ['utf-8', 'utf-8-sig', 'gbk', 'cp1252', 'latin-1']
    last_exc = None
    for enc in encodings:
        try:
            with open(path, 'r', encoding=enc) as f:
                return json.load(f), enc
        except Exception as e:
            last_exc = e
            continue
    raise last_exc


def wrap_file(path):
    try:
        data, used_enc = read_json_with_encodings(path)
    except Exception as e:
        raise RuntimeError(f"Could not read {path}: {e}")

    if already_wrapped(data):
        print(f"Skipped (already wrapped): {path}")
        return

    # backup original (preserve original encoding by writing as utf-8)
    backup = path + '.bak'
    try:
        with open(backup, 'w', encoding='utf-8') as b:
            json.dump(data, b, ensure_ascii=False, indent=2)
    except Exception as e:
        print(f"Warning: could not write backup for {path}: {e}")

    new = {"root": data}
    with open(path, 'w', encoding='utf-8') as f:
        json.dump(new, f, ensure_ascii=False, indent=2)
    print(f"Wrapped: {path}")


def main():
    cwd = os.getcwd()
    files = [f for f in os.listdir(cwd) if f.endswith('.json')]
    if not files:
        print('No .json files found in current directory.')
        return

    errors = []
    summary = {"wrapped": [], "skipped": [], "failed": []}
    for fn in sorted(files):
        try:
            wrap_file(fn)
            summary['wrapped'].append(fn)
        except RuntimeError as e:
            print(f"Failed: {fn} -> {e}")
            summary['failed'].append((fn, str(e)))
        except Exception as e:
            print(f"Unexpected error for {fn}: {e}")
            summary['failed'].append((fn, str(e)))

    print('\nSummary:')
    print(f"Wrapped: {len(summary['wrapped'])}")
    if summary['failed']:
        print('Failed files:')
        for fn, msg in summary['failed']:
            print(f" - {fn}: {msg}")


if __name__ == '__main__':
    main()
