using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace TqkLibrary.AdbDotNet
{
    /// <summary>
    /// 
    /// </summary>
    public static class AdbExtended
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static Bitmap ScreenShotExecOut(this Adb adb, CancellationToken cancellationToken = default)
            => (Bitmap)Bitmap.FromStream(adb.BuildAdbDeviceCommand($"exec-out screencap -p").Execute(cancellationToken, true).StdoutStream());
        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Bitmap> ScreenShotExecOutAsync(this Adb adb, CancellationToken cancellationToken = default)
            => (Bitmap)Bitmap.FromStream(await adb.BuildAdbDeviceCommand($"exec-out screencap -p").ExecuteAsync(cancellationToken, true).StdoutStreamAsync().ConfigureAwait(false));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static Bitmap? ScreenShotPull(this Adb adb, CancellationToken cancellationToken = default)
        {
            string androidPath = $"/sdcard/{Guid.NewGuid()}.img_file";
            string pcPath = Path.Combine(Directory.GetCurrentDirectory(), $"{Guid.NewGuid()}.png");
            try
            {
                if (!adb.Shell.BuildShellCommand($"screencap -p {androidPath}").Execute(cancellationToken, true).EnsureSucess())
                    return null;
                if (!adb.PullFile(androidPath, pcPath).Execute(cancellationToken, true).EnsureSucess())
                    return null;
            }
            finally
            {
                _ = adb.Shell.DeleteFile(androidPath).ExecuteAsync();
            }

            if (File.Exists(pcPath))
            {
                try
                {
                    byte[] buff = File.ReadAllBytes(pcPath);
                    MemoryStream memoryStream = new MemoryStream(buff);
                    return (Bitmap)Bitmap.FromStream(memoryStream);
                }
                finally
                {
                    File.Delete(pcPath);
                }
            }
            else return null;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<Bitmap?> ScreenShotPullAsync(this Adb adb, CancellationToken cancellationToken = default)
        {
            string androidPath = $"/sdcard/{Guid.NewGuid()}.screencap_file";
            string pcPath = Path.Combine(Directory.GetCurrentDirectory(), $"{Guid.NewGuid()}.png");
            try
            {
                if (!await adb.Shell.BuildShellCommand($"screencap -p {androidPath}").ExecuteAsync(cancellationToken, true).EnsureSucessAsync())
                    return null;
                if (!await adb.PullFile(androidPath, pcPath).ExecuteAsync(cancellationToken, true).EnsureSucessAsync())
                    return null;
            }
            finally
            {
                _ = adb.Shell.DeleteFile(androidPath).ExecuteAsync();
            }

            if (File.Exists(pcPath))
            {
                try
                {
#if NET5_0_OR_GREATER
                    byte[] buff = await File.ReadAllBytesAsync(pcPath, cancellationToken);
#else
                    byte[] buff = File.ReadAllBytes(pcPath);
#endif
                    MemoryStream memoryStream = new MemoryStream(buff);
                    return (Bitmap)Bitmap.FromStream(memoryStream);
                }
                finally
                {
                    File.Delete(pcPath);
                }
            }
            else return null;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="AdbException"></exception>
        public static Size GetScreenResolution(this Adb adb, CancellationToken cancellationToken = default)
        {
            string result = adb.Shell.BuildShellCommand("dumpsys display").Execute(cancellationToken, true).Stdout();
            return ParseScreenResolution(result);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="AdbException"></exception>
        public static async Task<Size> GetScreenResolutionAsync(this Adb adb, CancellationToken cancellationToken = default)
        {
            string result = await adb.Shell.BuildShellCommand("dumpsys display").ExecuteAsync(cancellationToken, true).StdoutAsync().ConfigureAwait(false);
            return ParseScreenResolution(result);
        }

        static readonly Regex _regexCurrentDisplayRect = new Regex(
            @"mCurrentDisplayRect=Rect\(\s*-?\d+\s*,\s*-?\d+\s*-\s*(?<w>\d+)\s*,\s*(?<h>\d+)\s*\)",
            RegexOptions.Compiled);
        internal static Size ParseScreenResolution(string dumpsysDisplay)
        {
            //filter on the PC side: Android has no Windows "Find" command
            Match match = _regexCurrentDisplayRect.Match(dumpsysDisplay ?? string.Empty);
            if (match.Success)
            {
                return new Size(
                    int.Parse(match.Groups["w"].Value, CultureInfo.InvariantCulture),
                    int.Parse(match.Groups["h"].Value, CultureInfo.InvariantCulture));
            }
            throw new AdbException(dumpsysDisplay ?? string.Empty, "shell dumpsys display failed", "shell dumpsys display", 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="isOn"></param>
        /// <param name="cancellationToken"></param>
        public static void PlanMode(this Adb adb, bool isOn, CancellationToken cancellationToken = default)
        {
            adb.Shell.BuildShellCommand($"settings put global airplane_mode_on {(isOn ? "1" : "0")}").Execute(cancellationToken, true);
            adb.Shell.BuildShellCommand("am broadcast -a android.intent.action.AIRPLANE_MODE").Execute(cancellationToken, true);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="adb"></param>
        /// <param name="isOn"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task PlanModeAsync(this Adb adb, bool isOn, CancellationToken cancellationToken = default)
        {
            await adb.Shell.BuildShellCommand($"settings put global airplane_mode_on {(isOn ? "1" : "0")}").ExecuteAsync(cancellationToken, true).ConfigureAwait(false);
            await adb.Shell.BuildShellCommand("am broadcast -a android.intent.action.AIRPLANE_MODE").ExecuteAsync(cancellationToken, true).ConfigureAwait(false);
        }
    }
}
