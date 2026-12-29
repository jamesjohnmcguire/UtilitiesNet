# UtilitiesNet Tasks

- [ ] Review public APIs for simpler or established .NET alternatives. Check caller expectations and supported target frameworks before recommending replacements. Preserve released signatures during 1.x and document or deprecate wrappers with a clear migration path.
  - Start with `FileUtils.ReplaceStringInFile`. Compare standard file and string APIs against the current encoding, file-sharing, and no-match behavior.
  - Review `FileUtils.AreFilesTheSame`. Clarify path equality versus content equality and compare stream-based alternatives. Include missing and unreadable files in the review.
  - Review `FileUtils.ReadBinaryOutput` and `FileUtils.StreamCopy` for overlap with `Stream.CopyTo`.
