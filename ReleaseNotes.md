# UtilitiesNet Release Notes

## Unreleased

- Added `ConfigurationSupport` to resolve platform-specific application data directories and file paths by organization and product. It defaults to local application data, accepts a different special folder, and validates directory and file names. The helpers only resolve paths, with directory creation left to callers.
