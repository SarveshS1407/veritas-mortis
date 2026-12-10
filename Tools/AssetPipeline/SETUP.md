# Veritas Mortis — Python Asset Pipeline Environment Setup

This directory uses an **isolated project-specific Python virtual environment** (`Tools/AssetPipeline/.venv/`) managed via `uv` so system Python is never modified.

## Prerequisites
- Python `3.13.x` (ARM64)
- `uv` (`>= 0.13`)

## Reproducible Setup
From the repository root (`/Users/kingpin/Developer/Veritas Mortis`):

```bash
uv venv Tools/AssetPipeline/.venv --python 3.13
uv pip install --python Tools/AssetPipeline/.venv/bin/python -r Tools/AssetPipeline/requirements.txt
```

## Verification
```bash
Tools/AssetPipeline/.venv/bin/python -c "import PIL, numpy, trimesh, pygltflib; print('Pillow', PIL.__version__, 'numpy', numpy.__version__, 'trimesh', trimesh.__version__, 'pygltflib', pygltflib.__version__)"
Tools/AssetPipeline/.venv/bin/python -m unittest discover -s Tools/AssetPipeline/tests -v
```

## Notes
- `Tools/AssetPipeline/.venv/` and `__pycache__/` are gitignored and must never be committed.
- Existing scripts (`veritas_asset_pipeline.py`, `pbr_map_generator.py`) run cleanly with `Tools/AssetPipeline/.venv/bin/python`.
