# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [1.5.0] - Unreleased
### Added
- Added .NET 10 and .NET 11 targets, alongside .NET Framework 4.5.1
- Added a test project

### Changed
- Projects converted to SDK style; the NuGet package is now created with `dotnet pack`
- Sample app now runs on .NET 11 with MahApps.Metro 3.0

### Fixed
- Notification buttons are now exposed to UI Automation (screen readers) as buttons on .NET, and in apps targeting recent .NET Framework versions

## [1.4.2] - 2018-10-18
### Fixed
- Fixed messages would not dismiss

## [1.4.1] - 2018-10-11
### Fixed
- Fixed problem where message with animation would trigger dismiss event before disapearing 

## [1.4.0] - 2018-06-09
### Added
- Added `WithAdditionalContent` feature

### Changed
- `NotificationHeaderTextStyle` and `NotificationMessageTextStyle` are now aligned left horizontally (instead of stretched)

### Fixed
- `INotificationAnimation` interface is now marked as public

## [1.3.1] - 2018-05-30
### Fixed
- Fixed message header foreground not set by `SetForeground` method call.

## [1.3.0] - 2018-05-03
### Added
- Added notification fade-out and fade-in animations.

## [1.2.0] - 2018-04-30
### Added
- Implemented support for setting custom text color with `Foreground` method.

## [1.1.0] - 2018-04-03
### Added
- Support for delayed dismiss `WithDelay` extension method for LINQ builder.

## [1.0.0] - 2017-03-08
### Added
- Initial release.
