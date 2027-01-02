//////////////////////////////////////////////////////////////////////////////
// <copyright file="FileUtilsTests.cs" company="Digital Zen Works">
// Copyright © 2006 - 2027 James John McGuire.
// </copyright>
//////////////////////////////////////////////////////////////////////////////

namespace DigitalZenWorks.Common.Utilities.Tests;

using System;
using System.IO;
using System.Text;
using NUnit.Framework;

/// <summary>
/// Tests file operations against temporary files and directories.
/// </summary>
[TestFixture]
internal sealed class FileUtilsTests
{
	/// <summary>
	/// Verifies that two files with unavailable contents compare unequal.
	/// </summary>
	/// <remarks>
	/// Both files exist and contain different data. Denying read sharing
	/// prevents either file from being hashed on Windows.
	/// </remarks>
	[Test]
	[Platform("Win")]
	public void AreFilesTheSameRejectsDifferentLockedFiles()
	{
		DirectoryInfo directory = Directory.CreateTempSubdirectory();
		string firstPath = Path.Combine(directory.FullName, "first.txt");
		string secondPath = Path.Combine(directory.FullName, "second.txt");

		try
		{
			File.WriteAllText(firstPath, "first");
			File.WriteAllText(secondPath, "second");

			using FileStream first = File.Open(
				firstPath, FileMode.Open, FileAccess.Read, FileShare.None);
			using FileStream second = File.Open(
				secondPath, FileMode.Open, FileAccess.Read, FileShare.None);

			bool equal = FileUtils.AreFilesTheSame(firstPath, secondPath);
			Assert.That(equal, Is.False);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	/// <summary>
	/// Verifies that two distinct missing paths do not compare equal.
	/// </summary>
	[Test]
	public void AreFilesTheSameRejectsTwoMissingFiles()
	{
		DirectoryInfo directory = Directory.CreateTempSubdirectory();
		string firstPath = Path.Combine(directory.FullName, "first.txt");
		string secondPath = Path.Combine(directory.FullName, "second.txt");

		try
		{
			bool equal = FileUtils.AreFilesTheSame(firstPath, secondPath);
			Assert.That(equal, Is.False);
		}
		finally
		{
			directory.Delete();
		}
	}

	/// <summary>
	/// Verifies that the returned writer can persist text to its file.
	/// </summary>
	[Test]
	public void GetWriteStreamObjectReturnsUsableWriter()
	{
		string path = Path.GetTempFileName();

		try
		{
			using (StreamWriter? writer = FileUtils.GetWriteStreamObject(path))
			{
				Assert.That(writer, Is.Not.Null);
				writer!.Write("hello");
			}

			string contents = File.ReadAllText(path);
			Assert.That(contents, Is.EqualTo("hello"));
		}
		finally
		{
			File.Delete(path);
		}
	}

	/// <summary>
	/// Verifies that binary output is returned byte for byte.
	/// </summary>
	[Test]
	public void ReadBinaryOutputPreservesBytes()
	{
		byte[] expected = [0x01, 0x00, 0xFF];
		using MemoryStream stream = new(expected);

		byte[]? actual = FileUtils.ReadBinaryOutput(stream);

		Assert.That(actual, Is.EqualTo(expected));
	}

	/// <summary>
	/// Verifies that a regex replacement can shorten a file.
	/// </summary>
	/// <remarks>
	/// The shorter result also detects a stale suffix left by a write
	/// that overwrites the beginning of the file without truncating it.
	/// </remarks>
	[Test]
	public void RegexStringInFileRewritesShorterContent()
	{
		string path = Path.GetTempFileName();

		try
		{
			File.WriteAllText(path, "item123");
			FileUtils.RegexStringInFile(path, "[0-9]+$", "x");

			string contents = File.ReadAllText(path);
			Assert.That(contents, Is.EqualTo("itemx"));
		}
		finally
		{
			File.Delete(path);
		}
	}

	/// <summary>
	/// Verifies that replacing text leaves exactly the expected content.
	/// </summary>
	/// <param name="oldValue">The text to look for.</param>
	/// <param name="expected">The complete expected file contents.</param>
	/// <param name="emitBom">Whether the UTF-8 file starts with a BOM.</param>
	[TestCase("bc", "ax", false)]
	[TestCase("bc", "ax", true)]
	[TestCase("missing", "abc", false)]
	public void ReplaceStringInFileWritesExpectedContent(
		string oldValue, string expected, bool emitBom)
	{
		string path = Path.GetTempFileName();

		try
		{
			UTF8Encoding encoding = new(emitBom);
			File.WriteAllText(path, "abc", encoding);
			FileUtils.ReplaceStringInFile(path, oldValue, "x");

			string contents = File.ReadAllText(path);
			Assert.That(contents, Is.EqualTo(expected));

			FileInfo file = new(path);
			int expectedBytes = encoding.GetByteCount(expected);
			expectedBytes += encoding.GetPreamble().Length;
			Assert.That(file.Length, Is.EqualTo(expectedBytes));
		}
		finally
		{
			File.Delete(path);
		}
	}

	/// <summary>
	/// Verifies that a directory is never treated as a missing file.
	/// </summary>
	[Test]
	public void TryDeleteLeavesDirectoryIntact()
	{
		DirectoryInfo directory = Directory.CreateTempSubdirectory();
		string path = directory.FullName;

		try
		{
			bool deleted = FileUtils.TryDelete(path);
			Assert.That(deleted, Is.False);

			bool exists = Directory.Exists(path);
			Assert.That(exists, Is.True);
		}
		finally
		{
			directory.Delete();
		}
	}

	/// <summary>
	/// Verifies that an invalid argument remains visible to the caller.
	/// </summary>
	[Test]
	public void TryDeleteRejectsEmptyPath()
	{
		Assert.That(
			() => FileUtils.TryDelete(string.Empty),
			Throws.TypeOf<ArgumentException>());
	}

	/// <summary>
	/// Verifies that a successful deletion removes the file.
	/// </summary>
	[Test]
	public void TryDeleteRemovesExistingFile()
	{
		string path = Path.GetTempFileName();

		try
		{
			bool deleted = FileUtils.TryDelete(path);
			Assert.That(deleted, Is.True);

			bool exists = File.Exists(path);
			Assert.That(exists, Is.False);
		}
		finally
		{
			File.Delete(path);
		}
	}

	/// <summary>
	/// Verifies that a locked file can be deleted after the lock is released.
	/// </summary>
	/// <remarks>
	/// On Windows, opening a file without delete sharing reproduces a
	/// sharing violation without relying on another process or a delay.
	/// </remarks>
	[Test]
	[Platform("Win")]
	public void TryDeleteReportsSharingViolation()
	{
		string path = Path.GetTempFileName();

		try
		{
			using (FileStream locked = File.Open(
				path, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				bool deleted = FileUtils.TryDelete(path);
				Assert.That(deleted, Is.False);

				bool exists = File.Exists(path);
				Assert.That(exists, Is.True);
			}

			bool retried = FileUtils.TryDelete(path);
			Assert.That(retried, Is.True);
		}
		finally
		{
			File.Delete(path);
		}
	}

	/// <summary>
	/// Verifies that cleanup succeeds when the file is already gone.
	/// </summary>
	[Test]
	public void TryDeleteSucceedsForMissingFile()
	{
		string path = Path.GetTempFileName();
		File.Delete(path);

		bool deleted = FileUtils.TryDelete(path);
		Assert.That(deleted, Is.True);
	}
}
