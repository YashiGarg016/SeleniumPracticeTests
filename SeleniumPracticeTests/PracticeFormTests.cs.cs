//using NUnit.Framework;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Support.UI;
//using System;
//using System.IO;
//using System.Linq;
//using System.Threading;

//namespace SeleniumPracticeTests
//{
//    public class PracticeFormTests : BaseTest
//    {
//        private IWebElement? TryFindInputByLabel(string labelText, int timeoutSeconds = 15)
//        {
//            var labelLower = labelText.ToLowerInvariant();
//            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
//            while (DateTime.UtcNow < end)
//            {
//                try
//                {
//                    // 1) label with exact visible text (case-insensitive)
//                    var labels = driver.FindElements(By.XPath(
//                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']"));
//                    foreach (var label in labels)
//                    {
//                        var forAttr = label.GetAttribute("for");
//                        if (!string.IsNullOrEmpty(forAttr))
//                        {
//                            var byId = driver.FindElements(By.Id(forAttr)).FirstOrDefault();
//                            if (byId != null) return byId;
//                        }

//                        var descendant = label.FindElements(By.XPath(".//input | .//textarea | .//select")).FirstOrDefault();
//                        if (descendant != null) return descendant;
//                    }

//                    // 2) label followed by input/textarea/select
//                    var following = driver.FindElements(By.XPath(
//                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']/following::input[1] | " +
//                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']/following::textarea[1] | " +
//                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']/following::select[1]"))
//                        .FirstOrDefault();
//                    if (following != null) return following;

//                    // 3) placeholder match
//                    var byPlaceholder = driver.FindElements(By.XPath($"//input[@placeholder] | //textarea[@placeholder]"))
//                                              .FirstOrDefault(e => (e.GetAttribute("placeholder") ?? "").Trim().Equals(labelText, StringComparison.OrdinalIgnoreCase));
//                    if (byPlaceholder != null) return byPlaceholder;

//                    // 4) aria-label match
//                    var byAria = driver.FindElements(By.XPath($"//input[@aria-label] | //textarea[@aria-label]"))
//                                       .FirstOrDefault(e => (e.GetAttribute("aria-label") ?? "").Trim().Equals(labelText, StringComparison.OrdinalIgnoreCase));
//                    if (byAria != null) return byAria;

//                    // 5) last resort: common ids/names
//                    var byCommon = driver.FindElements(By.CssSelector("input,textarea,select"))
//                                         .FirstOrDefault(e =>
//                                         {
//                                             var id = (e.GetAttribute("id") ?? "").ToLowerInvariant();
//                                             var name = (e.GetAttribute("name") ?? "").ToLowerInvariant();
//                                             return id.Contains(labelLower.Replace(" ", "")) || name.Contains(labelLower.Replace(" ", ""));
//                                         });
//                    if (byCommon != null) return byCommon;
//                }
//                catch (StaleElementReferenceException) { /* retry */ }

//                Thread.Sleep(200);
//            }

//            return null;
//        }

//        private IWebElement? FindSubmitButtonSafe(int timeoutSeconds = 10)
//        {
//            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
//            while (DateTime.UtcNow < end)
//            {
//                var btn = driver.FindElements(By.XPath("//button[normalize-space()='Submit' or contains(normalize-space(.),'Submit')]"))
//                                .FirstOrDefault(b => b.Displayed && b.Enabled);
//                if (btn != null) return btn;
//                Thread.Sleep(200);
//            }

//            return null;
//        }

//        private IWebElement? FindAgreeCheckboxSafe(int timeoutSeconds = 15)
//        {
//            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
//            while (DateTime.UtcNow < end)
//            {
//                try
//                {
//                    // Prefer label-based locator, fall back to id/name containing 'agree'
//                    var xpath =
//                        "//label[contains(translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'agree')]/descendant::input[@type='checkbox'][1] | " +
//                        "//input[@type='checkbox' and (contains(translate(@id,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'agree') or contains(translate(@name,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'agree'))]";
//                    var el = driver.FindElements(By.XPath(xpath)).FirstOrDefault(e => e.Displayed);
//                    if (el != null) return el;
//                }
//                catch (StaleElementReferenceException) { }
//                Thread.Sleep(200);
//            }

//            return null;
//        }

//        private void WaitForDocumentReady(int timeoutSeconds = 15)
//        {
//            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
//            wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").ToString() == "complete");
//        }

//        private bool WaitForFormSubmission(string initialUrl, int timeoutSeconds = 15)
//        {
//            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
//            while (DateTime.UtcNow < end)
//            {
//                try
//                {
//                    if (driver.Url != initialUrl) return true;
//                    var body = (driver.PageSource ?? "").ToLowerInvariant();
//                    if (body.Contains("thank") || body.Contains("success") || body.Contains("submitted") || body.Contains("thank you")) return true;

//                    // if submit button disappears, likely submission handled
//                    var submit = driver.FindElements(By.XPath("//button[normalize-space()='Submit' or contains(normalize-space(.),'Submit')]")).FirstOrDefault();
//                    if (submit == null) return true;
//                }
//                catch (WebDriverException) { /* ignore transient issues */ }

//                Thread.Sleep(250);
//            }

//            return false;
//        }

//        [Test]
//        public void OpenPracticeForm()
//        {
//            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
//            WaitForDocumentReady();

//            Assert.That(driver.Url.Contains("AutomationPracticeForm"),
//                "Page did not load correctly.");
//        }

//        [Test]
//        public void FirstNameField_ShouldAcceptValidName()
//        {
//            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
//            WaitForDocumentReady();

//            var firstName = TryFindInputByLabel("First Name") ?? TryFindInputByLabel("FirstName");
//            Assert.That(firstName, Is.Not.Null, "Could not find First Name input.");
//            firstName!.Clear();
//            firstName.SendKeys("Yashi");

//            var email = TryFindInputByLabel("Email");
//            Assert.That(email, Is.Not.Null, "Could not find Email input.");
//            email!.Clear();
//            email.SendKeys("test@example.com");

//            var submit = FindSubmitButtonSafe();
//            Assert.That(submit, Is.Not.Null, "Submit button not found or not clickable.");
//            var initialUrl = driver.Url;
//            submit!.Click();

//            var submitted = WaitForFormSubmission(initialUrl);
//            Assert.That(submitted, Is.True, "Form did not submit or navigate to a success state.");
//        }

//        [Test]
//        public void AgreeCheckbox_BlocksSubmission_WhenUnchecked_AndAllows_WhenChecked()
//        {
//            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
//            WaitForDocumentReady();

//            var submit = FindSubmitButtonSafe();
//            Assert.That(submit, Is.Not.Null, "Submit button not found or not clickable.");

//            var agree = FindAgreeCheckboxSafe();
//            Assert.That(agree, Is.Not.Null, "Agree checkbox not found.");

//            var initialUrl = driver.Url;

//            // CASE 1: unchecked -> should NOT submit
//            submit!.Click();
//            Thread.Sleep(500); // allow client-side validation/tooltip

//            var js = (IJavaScriptExecutor)driver;

//            // Prefer HTML5 validity + validationMessage (browser-native message)
//            var isValidObj = js.ExecuteScript("return arguments[0] && arguments[0].checkValidity ? arguments[0].checkValidity() : null;", agree);
//            Assert.That(isValidObj is bool vb && vb == false, "Agree checkbox should be invalid when unchecked.");

//            var validationMsgObj = js.ExecuteScript("return (arguments[0] && arguments[0].validationMessage) ? arguments[0].validationMessage : '';", agree);
//            var validationMsg = (validationMsgObj as string) ?? string.Empty;

//            if (!string.IsNullOrEmpty(validationMsg))
//            {
//                // message text can vary by browser/locale; assert non-empty and indicative
//                Assert.That(validationMsg.Trim().Length > 0, "Expected non-empty browser validation message when checkbox is unchecked.");
//            }
//            else
//            {
//                // fallback: some tooltips are rendered outside DOM; verify URL didn't change and submit button still present
//                Assert.That(driver.Url, Is.EqualTo(initialUrl), "Page navigated even though checkbox was unchecked.");
//                var submitStillPresent = FindSubmitButtonSafe(1);
//                Assert.That(submitStillPresent, Is.Not.Null, "Submit button disappeared unexpectedly.");
//            }

//            // CASE 2: check -> should submit
//            agree!.Click();
//            Thread.Sleep(300);

//            submit.Click();

//            var submittedAfterChecked = WaitForFormSubmission(initialUrl, 8);
//            Assert.That(submittedAfterChecked, Is.True, "Form did not submit after checking the Agree box.");
//        }



//        [Test]
//        public void FileUploadField_ShouldAcceptAFile()
//        {
//            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
//            WaitForDocumentReady();

//            var firstName = TryFindInputByLabel("First Name");
//            Assert.That(firstName, Is.Not.Null, "Could not find First Name input.");
//            firstName!.Clear();
//            firstName.SendKeys("Yashi");

//            var email = TryFindInputByLabel("Email");
//            Assert.That(email, Is.Not.Null, "Could not find Email input.");
//            email!.Clear();
//            email.SendKeys("test@example.com");

//            var tempFile = Path.Combine(Path.GetTempPath(), $"sample_{Guid.NewGuid()}.txt");
//            File.WriteAllText(tempFile, "test-upload");
//            try
//            {
//                IWebElement? fileInput = TryFindInputByLabel("Upload file", 3);
//                if (fileInput == null)
//                {
//                    fileInput = driver.FindElements(By.XPath("//input[@type='file']")).FirstOrDefault();
//                }
//                Assert.That(fileInput, Is.Not.Null, "File input element not found.");
//                fileInput!.SendKeys(tempFile);

//                var submit = FindSubmitButtonSafe();
//                Assert.That(submit, Is.Not.Null, "Submit button not found or not clickable.");
//                var initialUrl = driver.Url;
//                submit!.Click();

//                var submitted = WaitForFormSubmission(initialUrl);
//                Assert.That(submitted, Is.True, "File upload form did not submit or navigate to success state.");
//            }
//            finally
//            {
//                try { File.Delete(tempFile); } catch { }
//            }
//        }
//    }
//}

using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;
using System.Threading;

namespace SeleniumPracticeTests
{
    public class PracticeFormTests : BaseTest
    {
        private IWebElement? TryFindInputByLabel(string labelText, int timeoutSeconds = 15)
        {
            var labelLower = labelText.ToLowerInvariant();
            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
            while (DateTime.UtcNow < end)
            {
                try
                {
                    // 1) label with exact visible text (case-insensitive)
                    var labels = driver.FindElements(By.XPath(
                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']"));
                    foreach (var label in labels)
                    {
                        var forAttr = label.GetAttribute("for");
                        if (!string.IsNullOrEmpty(forAttr))
                        {
                            var byId = driver.FindElements(By.Id(forAttr)).FirstOrDefault();
                            if (byId != null) return byId;
                        }

                        var descendant = label.FindElements(By.XPath(".//input | .//textarea | .//select")).FirstOrDefault();
                        if (descendant != null) return descendant;
                    }

                    // 2) label followed by input/textarea/select
                    var following = driver.FindElements(By.XPath(
                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']/following::input[1] | " +
                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']/following::textarea[1] | " +
                        $"//label[translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz') = '{labelLower}']/following::select[1]"))
                        .FirstOrDefault();
                    if (following != null) return following;

                    // 3) placeholder match
                    var byPlaceholder = driver.FindElements(By.XPath($"//input[@placeholder] | //textarea[@placeholder]"))
                                              .FirstOrDefault(e => (e.GetAttribute("placeholder") ?? "").Trim().Equals(labelText, StringComparison.OrdinalIgnoreCase));
                    if (byPlaceholder != null) return byPlaceholder;

                    // 4) aria-label match
                    var byAria = driver.FindElements(By.XPath($"//input[@aria-label] | //textarea[@aria-label]"))
                                       .FirstOrDefault(e => (e.GetAttribute("aria-label") ?? "").Trim().Equals(labelText, StringComparison.OrdinalIgnoreCase));
                    if (byAria != null) return byAria;

                    // 5) last resort: common ids/names
                    var byCommon = driver.FindElements(By.CssSelector("input,textarea,select"))
                                         .FirstOrDefault(e =>
                                         {
                                             var id = (e.GetAttribute("id") ?? "").ToLowerInvariant();
                                             var name = (e.GetAttribute("name") ?? "").ToLowerInvariant();
                                             return id.Contains(labelLower.Replace(" ", "")) || name.Contains(labelLower.Replace(" ", ""));
                                         });
                    if (byCommon != null) return byCommon;
                }
                catch (StaleElementReferenceException) { /* retry */ }

                Thread.Sleep(200);
            }

            return null;
        }

        private IWebElement? FindSubmitButtonSafe(int timeoutSeconds = 10)
        {
            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
            while (DateTime.UtcNow < end)
            {
                var btn = driver.FindElements(By.XPath("//button[normalize-space()='Submit' or contains(normalize-space(.),'Submit')]"))
                                .FirstOrDefault(b => b.Displayed && b.Enabled);
                if (btn != null) return btn;
                Thread.Sleep(200);
            }

            return null;
        }

        private IWebElement? FindAgreeCheckboxSafe(int timeoutSeconds = 15)
        {
            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
            while (DateTime.UtcNow < end)
            {
                try
                {
                    // Prefer label-based locator, fall back to id/name containing 'agree'
                    var xpath =
                        "//label[contains(translate(normalize-space(.),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'agree')]/descendant::input[@type='checkbox'][1] | " +
                        "//input[@type='checkbox' and (contains(translate(@id,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'agree') or contains(translate(@name,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),'agree'))]";
                    var el = driver.FindElements(By.XPath(xpath)).FirstOrDefault(e => e.Displayed);
                    if (el != null) return el;
                }
                catch (StaleElementReferenceException) { }
                Thread.Sleep(200);
            }

            return null;
        }

        // small reusable WaitUntil wrapper
        private void WaitUntil(Func<IWebDriver, bool> condition, int timeoutSeconds = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.Until(d => condition(d));
        }

        private void WaitForDocumentReady(int timeoutSeconds = 15)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").ToString() == "complete");
        }

        // waits until the element exposes a non-empty validationMessage (native HTML5 validation)
        private void WaitForElementValidationMessage(IWebElement element, int timeoutSeconds = 3)
        {
            var js = (IJavaScriptExecutor)driver;
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.Until(d =>
            {
                var msg = js.ExecuteScript("return (arguments[0] && arguments[0].validationMessage) ? arguments[0].validationMessage : '';", element) as string;
                return !string.IsNullOrEmpty(msg);
            });
        }

        // waits until the element's checked property is true
        private void WaitForElementChecked(IWebElement element, int timeoutSeconds = 5)
        {
            var js = (IJavaScriptExecutor)driver;
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.Until(d => (bool)js.ExecuteScript("return !!arguments[0].checked;", element));
        }

        private bool WaitForFormSubmission(string initialUrl, int timeoutSeconds = 15)
        {
            var end = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutSeconds);
            while (DateTime.UtcNow < end)
            {
                try
                {
                    if (driver.Url != initialUrl) return true;
                    var body = (driver.PageSource ?? "").ToLowerInvariant();
                    if (body.Contains("thank") || body.Contains("success") || body.Contains("submitted") || body.Contains("thank you")) return true;

                    // if submit button disappears, likely submission handled
                    var submit = driver.FindElements(By.XPath("//button[normalize-space()='Submit' or contains(normalize-space(.),'Submit')]")).FirstOrDefault();
                    if (submit == null) return true;
                }
                catch (WebDriverException) { /* ignore transient issues */ }

                Thread.Sleep(250);
            }

            return false;
        }

        // retry wrapper for flaky assertions
        private void RetryAssert(Action assertion, int attempts = 3, int delayMs = 250)
        {
            for (var i = 0; i < attempts; i++)
            {
                try
                {
                    assertion();
                    return;
                }
                catch (AssertionException) when (i < attempts - 1)
                {
                    Thread.Sleep(delayMs);
                }
            }
        }

        [Test]
        public void OpenPracticeForm()
        {
            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
            WaitForDocumentReady();

            Assert.That(driver.Url.Contains("AutomationPracticeForm"),
                "Page did not load correctly.");
        }

        [Test]
        public void FirstNameField_ShouldAcceptValidName()
        {
            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
            WaitForDocumentReady();

            var firstName = TryFindInputByLabel("First Name") ?? TryFindInputByLabel("FirstName");
            Assert.That(firstName, Is.Not.Null, "Could not find First Name input.");
            firstName!.Clear();
            firstName.SendKeys("Yashi");

            var email = TryFindInputByLabel("Email");
            Assert.That(email, Is.Not.Null, "Could not find Email input.");
            email!.Clear();
            email.SendKeys("test@example.com");

            var submit = FindSubmitButtonSafe();
            Assert.That(submit, Is.Not.Null, "Submit button not found or not clickable.");
            var initialUrl = driver.Url;
            submit!.Click();

            var submitted = WaitForFormSubmission(initialUrl);
            Assert.That(submitted, Is.True, "Form did not submit or navigate to a success state.");
        }

        [Test]
        public void DOBField_IsRequired()
        {
            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
            WaitForDocumentReady();

            // resilient lookup for DOB field
            var dob = TryFindInputByLabel("Date of Birth") ??
                      TryFindInputByLabel("DOB") ??
                      TryFindInputByLabel("Date Of Birth") ??
                      TryFindInputByLabel("Birth Date");

            Assert.That(dob, Is.Not.Null, "DOB input not found.");
            dob!.Clear();

            var submit = FindSubmitButtonSafe();
            Assert.That(submit, Is.Not.Null, "Submit button not found or not clickable.");

            // submit with empty DOB, expect native validation to block
            submit!.Click();

            // Wait for browser validation bubble via validationMessage property
            RetryAssert(() => WaitForElementValidationMessage(dob), attempts: 3, delayMs: 300);

            var js = (IJavaScriptExecutor)driver;
            var validityObj = js.ExecuteScript("return arguments[0] && arguments[0].checkValidity ? arguments[0].checkValidity() : null;", dob);
            Assert.That(validityObj is bool vb && vb == false, "DOB should be invalid when empty.");
        }

        [Test]
        public void AgreeCheckbox_BlocksSubmission_WhenUnchecked_AndAllows_WhenChecked()
        {
            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
            WaitForDocumentReady();

            var submit = FindSubmitButtonSafe();
            Assert.That(submit, Is.Not.Null, "Submit button not found or not clickable.");

            var agree = FindAgreeCheckboxSafe();
            Assert.That(agree, Is.Not.Null, "Agree checkbox not found.");

            var initialUrl = driver.Url;

            // CASE 1: unchecked -> should NOT submit
            submit!.Click();

            // prefer waiting for element validation message rather than sleeping
            RetryAssert(() => WaitForElementValidationMessage(agree), attempts: 3, delayMs: 300);

            var js = (IJavaScriptExecutor)driver;

            var isValidObj = js.ExecuteScript("return arguments[0] && arguments[0].checkValidity ? arguments[0].checkValidity() : null;", agree);
            Assert.That(isValidObj is bool vb2 && vb2 == false, "Agree checkbox should be invalid when unchecked.");

            var validationMsgObj = js.ExecuteScript("return (arguments[0] && arguments[0].validationMessage) ? arguments[0].validationMessage : '';", agree);
            var validationMsg = (validationMsgObj as string) ?? string.Empty;
            Assert.That(validationMsg.Trim().Length > 0, "Expected non-empty browser validation message when checkbox is unchecked.");

            // CASE 2: check -> should submit
            agree!.Click();
            WaitForElementChecked(agree);

            submit.Click();

            var submittedAfterChecked = WaitForFormSubmission(initialUrl, 8);
            Assert.That(submittedAfterChecked, Is.True, "Form did not submit after checking the Agree box.");
        }

        [Test]
        public void FileUploadField_ShouldAcceptAFile()
        {
            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
            WaitForDocumentReady();

            var firstName = TryFindInputByLabel("First Name");
            Assert.That(firstName, Is.Not.Null, "Could not find First Name input.");
            firstName!.Clear();
            firstName.SendKeys("Yashi");

            var email = TryFindInputByLabel("Email");
            Assert.That(email, Is.Not.Null, "Could not find Email input.");
            email!.Clear();
            email.SendKeys("test@example.com");

            var tempFile = Path.Combine(Path.GetTempPath(), $"sample_{Guid.NewGuid()}.txt");
            File.WriteAllText(tempFile, "test-upload");
            try
            {
                IWebElement? fileInput = TryFindInputByLabel("Upload file", 3);
                if (fileInput == null)
                {
                    fileInput = driver.FindElements(By.XPath("//input[@type='file']")).FirstOrDefault();
                }
                Assert.That(fileInput, Is.Not.Null, "File input element not found.");
                fileInput!.SendKeys(tempFile);

                var submit = FindSubmitButtonSafe();
                Assert.That(submit, Is.Not.Null, "Submit button not found or not clickable.");
                var initialUrl = driver.Url;
                submit!.Click();

                var submitted = WaitForFormSubmission(initialUrl);
                Assert.That(submitted, Is.True, "File upload form did not submit or navigate to success state.");
            }
            finally
            {
                try { File.Delete(tempFile); } catch { }
            }
        }
    }
}