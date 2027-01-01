//////////////////////////////////////////////////////////////////////////////
// <copyright file="ConfigurationSupport.cs" company="Digital Zen Works">
// Copyright © 2006 - 2027 James John McGuire.
// </copyright>
//////////////////////////////////////////////////////////////////////////////

namespace DigitalZenWorks.Common.Utilities;

using System;
using System.IO;

/// <summary>
/// Resolves application data paths without creating files or directories.
/// </summary>
public static class ConfigurationSupport
{
	private static readonly char[] DisallowedPathCharacters = ['/', '\\', ':'];

	/// <summary>
	/// Gets the platform-specific application data directory.
	/// </summary>
	/// <param name="organization">The organization directory name.</param>
	/// <param name="product">The product directory name.</param>
	/// <param name="specialFolder">The operating system folder to use.</param>
	/// <returns>The application data directory.</returns>
	public static string GetDataDirectory(
		string organization,
		string product,
		Environment.SpecialFolder specialFolder =
			Environment.SpecialFolder.LocalApplicationData)
	{
		string baseDirectory = Environment.GetFolderPath(specialFolder);

		string directory =
			BuildDataDirectoryPath(baseDirectory, organization, product);

		return directory;
	}

	/// <summary>
	/// Gets a file path within the application data directory.
	/// </summary>
	/// <param name="organization">The organization directory name.</param>
	/// <param name="product">The product directory name.</param>
	/// <param name="fileName">A filename without directory components.</param>
	/// <param name="specialFolder">The operating system folder to use.</param>
	/// <returns>The file path.</returns>
	public static string GetDataFilePath(
		string organization,
		string product,
		string fileName,
		Environment.SpecialFolder specialFolder =
			Environment.SpecialFolder.LocalApplicationData)
	{
		ValidateSegment(fileName, nameof(fileName));

		string directory = GetDataDirectory(
			organization, product, specialFolder);
		string path = Path.Combine(directory, fileName);

		return path;
	}

	/// <summary>
	/// Combines an application data root with the application name.
	/// </summary>
	/// <param name="baseDirectory">The platform's
	/// application data root.</param>
	/// <param name="organization">The organization directory name.</param>
	/// <param name="product">The product directory name.</param>
	/// <returns>The application data directory.</returns>
	internal static string BuildDataDirectoryPath(
		string baseDirectory,
		string organization,
		string product)
	{
		ValidateSegment(organization, nameof(organization));
		ValidateSegment(product, nameof(product));

		if (string.IsNullOrWhiteSpace(baseDirectory) ||
			!IsAbsolutePath(baseDirectory))
		{
			string message = "The operating system did not provide an " +
				"absolute application data directory.";

			throw new InvalidOperationException(message);
		}

		string directory = Path.Combine(
			baseDirectory, organization, product);

		return directory;
	}

	private static bool IsAbsolutePath(string path)
	{
#if NETSTANDARD2_0
		string? root = Path.GetPathRoot(path);
		bool absolute = false;
		if (root != null && root.Length > 0)
		{
			absolute = true;
			if (Path.DirectorySeparatorChar == '\\')
			{
				// A bare drive or separator depends on the working directory.
				absolute = root.Length > 1 &&
					(root[1] != ':' || root.Length > 2);
			}
		}

		return absolute;
#else
		return Path.IsPathFullyQualified(path);
#endif
	}

	private static void ValidateSegment(string segment, string parameterName)
	{
		if (string.IsNullOrWhiteSpace(segment) ||
			segment[segment.Length - 1] is '.' or ' ' ||
			segment.IndexOfAny(DisallowedPathCharacters) >= 0 ||
			segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			throw new ArgumentException(
				"Use one non-empty path name without directory components.",
				parameterName);
		}
	}
}
