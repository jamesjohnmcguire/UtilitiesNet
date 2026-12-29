//////////////////////////////////////////////////////////////////////////////
// <copyright file="FileUtilsTests.cs" company="Digital Zen Works">
// Copyright © 2006 - 2026 James John McGuire.
// </copyright>
//////////////////////////////////////////////////////////////////////////////

namespace DigitalZenWorks.Common.Utilities.Tests;

using System;
using System.IO;
using NUnit.Framework;

/// <summary>
/// Tests file operations against temporary files and directories.
/// </summary>
[TestFixture]
internal sealed class FileUtilsTests
{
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
