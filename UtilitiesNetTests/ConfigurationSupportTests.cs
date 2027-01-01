//////////////////////////////////////////////////////////////////////////////
// <copyright file="ConfigurationSupportTests.cs" company="Digital Zen Works">
// Copyright © 2006 - 2027 James John McGuire.
// </copyright>
//////////////////////////////////////////////////////////////////////////////

namespace DigitalZenWorks.Common.Utilities.Tests;

using System;
using System.IO;
using NUnit.Framework;

/// <summary>
/// Checks how application data paths are resolved and validated.
/// </summary>
internal sealed class ConfigurationSupportTests
{
	/// <summary>
	/// Checks that both helpers use the selected operating system folder.
	/// </summary>
	[Test]
	public static void UsesSelectedFolderForDirectoryAndFile()
	{
		const Environment.SpecialFolder Folder =
			Environment.SpecialFolder.UserProfile;
		string root = Environment.GetFolderPath(Folder);
		string expectedDirectory = Path.Combine(
			root, "Example Org", "Product");
		string expectedFile = Path.Combine(expectedDirectory, "app.log");

		string directory = ConfigurationSupport.GetDataDirectory(
			"Example Org", "Product", Folder);
		string file = ConfigurationSupport.GetDataFilePath(
			"Example Org", "Product", "app.log", Folder);

		Assert.That(directory, Is.EqualTo(expectedDirectory));
		Assert.That(file, Is.EqualTo(expectedFile));
	}

	/// <summary>
	/// Rejects components that could change the parent path.
	/// </summary>
	/// <param name="segment">An invalid name.</param>
	[TestCase("")]
	[TestCase(" ")]
	[TestCase(".")]
	[TestCase("..")]
	[TestCase(".. ")]
	[TestCase("/outside")]
	[TestCase("sub/file")]
	[TestCase(@"C:\outside")]
	[TestCase(@"sub\file")]
	[TestCase("C:outside")]
	public static void RejectsInvalidPathComponents(string segment)
	{
		ArgumentException? organization = Assert.Throws<ArgumentException>(
			() => ConfigurationSupport.GetDataDirectory(segment, "Product"));
		ArgumentException? product = Assert.Throws<ArgumentException>(
			() => ConfigurationSupport.GetDataDirectory(
				"Organization", segment));
		ArgumentException? file = Assert.Throws<ArgumentException>(
			() => ConfigurationSupport.GetDataFilePath(
				"Organization", "Product", segment));

		Assert.That(organization?.ParamName, Is.EqualTo("organization"));
		Assert.That(product?.ParamName, Is.EqualTo("product"));
		Assert.That(file?.ParamName, Is.EqualTo("fileName"));
	}
}
