using Microsoft.VisualStudio.TestTools.UnitTesting;
using ModLib.Helper;
using System.Reflection;

namespace UnitTests.ModLib
{
    [TestClass]
    public class ConfHelperTests
    {
        private static string ResolveChineseFallback(string chinese, string english, bool hasChineseField)
        {
            var method = typeof(ConfHelper).GetMethod("ResolveChineseFallback", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(method);
            return (string)method.Invoke(null, new object[] { chinese, english, hasChineseField });
        }

        [TestMethod, Description("A missing Chinese field uses English, including over a stale value after a language reload; a configured Chinese value wins")]
        public void ResolveChineseFallback_UsesEnglishOnlyWhenChineseIsMissing()
        {
            Check.Eq("English", ResolveChineseFallback("Old locale", "English", false), "missing field replaces stale locale");
            Check.Eq("English", ResolveChineseFallback(string.Empty, "English", true), "empty Chinese field falls back");
            Check.Eq("中文", ResolveChineseFallback("中文", "English", true), "configured Chinese is kept");
            Check.Eq("已有中文", ResolveChineseFallback("已有中文", string.Empty, false), "no English text leaves current text");
        }
    }
}
