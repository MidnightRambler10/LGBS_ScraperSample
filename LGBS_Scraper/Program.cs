using LGBS_Scraper;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

class Program
{
    static List<Record> records = new List<Record>();

    static string CountyState = null;


    static void Main(string[] args)
    {
        var driver = OpenTaxSalesMap();

        CycleCounties(driver);

        driver.Quit();


        Console.WriteLine();
        Console.WriteLine($"Scraping complete.");
        Console.WriteLine($"Total records scraped: {records.Count}");
    }



    public static IWebDriver OpenTaxSalesMap()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");

        IWebDriver driver = new ChromeDriver(options);

        string url = "https://taxsales.lgbs.com/map?lat=31.319857630088347&lon=-100.0768425&zoom=6&offset=0&ordering=precinct,sale_nbr,uid&sale_type=SALE,RESALE,STRUCK%20OFF,FUTURE%20SALE&in_bbox=-112.7330925,23.477356846509046,-87.4205925,38.56019539593789";



        driver.Navigate().GoToUrl(url);

        // give the page 2 seconds to load
        Thread.Sleep(2000);

        // check if the I Agree button exists
        var buttons = driver.FindElements(By.XPath("//button[contains(@class,'btn') and contains(@class,'btn-primary')]"));
        if (buttons.Count > 0)
        {
            buttons[0].Click();
        }


        return driver;
    }

    public static void CycleDates(IWebDriver driver)
    {
        var SaleDateDiv = driver.FindElements(By.XPath("//div[contains(@class,'filter-bar')]/div[4]"));

        if (SaleDateDiv.Count > 0)
        {
            var div = SaleDateDiv[0];

            // find the ul with class 'dropdown-menu' inside this div
            var ulElements = div.FindElements(By.XPath(".//ul[contains(@class,'dropdown-menu')]"));
            if (ulElements.Count == 0)
                return;

            var ul = ulElements[0];

            // get total number of button-date elements once
            int totalDates = ul.FindElements(By.XPath(".//button-date")).Count;

            for (int i = 0; i < totalDates; i++)
            {
                // click the dropdown toggle to open the ul before every click
                var toggleButtons = div.FindElements(By.TagName("button"));
                if (toggleButtons.Count > 0)
                {
                    toggleButtons[0].Click();
                    Thread.Sleep(500); // wait for dropdown to open
                }

                // re-query the button-date element at index i
                var SaleDates = ul.FindElements(By.XPath(".//button-date"));
                if (i >= SaleDates.Count)
                    break; // safety check

                var currentDate = SaleDates[i];

                if (currentDate.Displayed && currentDate.Enabled)
                {
                    Console.WriteLine($"Clicking date: {currentDate.Text}");
                    currentDate.Click();
                    Thread.Sleep(10000); // wait for DOM update
                    //DownloadCountyAuctionList(driver);
                    CyclePages(driver);

                }
            }

            // -------------------------------------------------------
            // ✅ CLEAR FILTER AFTER ALL DATES HAVE BEEN CLICKED
            // -------------------------------------------------------

            // open dropdown to expose Clear Filter
            var finalToggle = div.FindElements(By.TagName("button"));
            if (finalToggle.Count > 0)
            {
                finalToggle[0].Click();
                Thread.Sleep(500);
            }

            var allDatesAfter = ul.FindElements(By.XPath(".//button-clear"));
            if (allDatesAfter.Count > 0)
            {
                var clearFilter = allDatesAfter[0]; // always Clear Filter
                clearFilter.Click();
                Thread.Sleep(800);

                div.Click();     // collapse dropdown / apply change
                Thread.Sleep(300);
            }
        }
    }


    public static void CycleCounties(IWebDriver driver)
    {
        var CountyDiv = driver.FindElements(By.XPath("//div[contains(@class,'filter-bar')]/div[2]"));

        if (CountyDiv.Count == 0)
            return;

        var div = CountyDiv[0];

        // now get the ul
        var ulElements = div.FindElements(By.XPath(".//ul[contains(@class,'dropdown-menu')]"));
        if (ulElements.Count == 0)
            return;

        var ul = ulElements[0];

        // get total number of counties after dropdown is open
        int totalCounties = ul.FindElements(By.XPath(".//button-item")).Count;

        for (int i = 0; i < totalCounties; i++)
        {
            // open dropdown before each click (it collapses after selection)
            var toggleButtons = div.FindElements(By.XPath(".//button[@type='button']"));
            if (toggleButtons.Count > 0)
            {
                toggleButtons[0].Click();
                Thread.Sleep(500);
            }



            // re-query the button-item by index
            var counties = ul.FindElements(By.XPath(".//button-item"));
            if (i >= counties.Count)
                break;

            var currentCounty = counties[i];

            if (currentCounty.Displayed && currentCounty.Enabled)
            {
                Console.WriteLine($"Clicking county: {currentCounty.Text}");
                CountyState = currentCounty.Text;
                currentCounty.Click();
                Thread.Sleep(15000); // wait for DOM update
                CycleDates(driver);
            }
        }


    }


    public static void DownloadCountyAuctionList(IWebDriver driver)
    {
        // Find the div with class 'title-bar'
        var titleBarDivs = driver.FindElements(By.ClassName("title-bar"));
        if (titleBarDivs.Count == 0)
            return;

        var titleBarDiv = titleBarDivs[0];

        // Find the div with class 'pull-right' inside title-bar
        var pullRightDivs = titleBarDiv.FindElements(By.ClassName("pull-right"));
        if (pullRightDivs.Count == 0)
            return;

        var pullRightDiv = pullRightDivs[0];

        // Get all child divs
        var childDivs = pullRightDiv.FindElements(By.XPath("./div"));

        // Ensure there are at least 5 child divs
        if (childDivs.Count < 5)
            return;

        // Get the 5th child div
        var fifthDiv = childDivs[4];

        // Find the button inside the 5th div
        var buttons = fifthDiv.FindElements(By.TagName("button"));
        if (buttons.Count == 0)
            return;

        var downloadButton = buttons[0];

        // Click the button to show the dropdown
        if (downloadButton.Displayed && downloadButton.Enabled)
        {
            Console.WriteLine("Clicking the download button for county auction list...");
            downloadButton.Click();
            Thread.Sleep(1000); // wait for dropdown to appear
        }
        else
        {
            return;
        }

        // Find the ul with class 'dropdown-menu' that appears
        var dropdownUls = fifthDiv.FindElements(By.XPath(".//ul[contains(@class,'dropdown-menu')]"));
        if (dropdownUls.Count == 0)
            return;

        var dropdownUl = dropdownUls[0];

        // Find the CSV link inside the ul
        var csvLinks = dropdownUl.FindElements(By.XPath(".//a[contains(text(),'CSV report')]"));
        if (csvLinks.Count == 0)
            return;

        var csvLink = csvLinks[0];

        // Click the CSV link
        //if (csvLink.Displayed && csvLink.Enabled)
        {
            Console.WriteLine("Clicking the CSV report link...");
            csvLink.Click();
            Thread.Sleep(10000); // wait for download to start
        }
    }

    public static void CyclePages(IWebDriver driver)
    {
        bool paginationExists = driver.FindElements(
            By.XPath("//div[contains(@class,'pagination-centered') and contains(@class,'ng-scope')]")
        ).Count > 0;

        if (paginationExists == true)
        {
            while (true)
            {
                var items = driver.FindElements(
                    By.XPath("//li[@ng-if='::directionLinks']")
                );

                if (items.Count == 0)
                    break; // safety exit

                IWebElement lastLi = items.Last();

                string classAttr = lastLi.GetAttribute("class") ?? "";

                ScrapRecords(driver);

                // STOP when it does NOT contain 'active'
                if (classAttr.Contains("disabled"))
                    break;


                // Otherwise continue (click, scrape, etc.)
                IWebElement link = lastLi.FindElement(By.TagName("a"));
                link.Click();

                Thread.Sleep(7000); // allow Angular to update
            }

        }
        else
        {
            ScrapRecords(driver);
        }
    }

    public static void ScrapRecords(IWebDriver driver)
    {
        Thread.Sleep(3000);

        var results = driver.FindElements(
                   By.CssSelector("div.result-excerpt")
               );



        foreach (var result in results)
        {

            try
            {
                // 1️⃣ Click "More details" link
                var moreDetailsLink = result.FindElement(By.CssSelector("a.view-more"));
                moreDetailsLink.Click();

                Thread.Sleep(3000);



                // 3️⃣ Scrape modal content
                var modal = driver.FindElement(By.CssSelector("property-detail-info"));

                var moreLegal = modal.FindElement(
        By.CssSelector("a[ng-click='detail.expandedLegal = true']")
    );

                if (moreLegal.Displayed)
                {
                    moreLegal.Click(); // click without waiting
                    Console.WriteLine("Clicked 'more...' to expand legal description.");
                }
                var rec = new Record();
                rec.DateTimeCaptured = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Address
                var h1 = modal.FindElement(By.TagName("h1"));
                string fullAddress = h1.Text.Split('\n')[0].Trim();
                rec.Address = fullAddress;
                rec.County = (CountyState?.Split(',')[0] ?? "").Trim();
                rec.State = (CountyState?.Contains(",") == true ? CountyState.Substring(CountyState.IndexOf(',') + 1).Trim() : "");

                // <dt>/<dd> key-value pairs
                var dtElements = modal.FindElements(By.TagName("dt"));
                var ddElements = modal.FindElements(By.TagName("dd"));

                for (int i = 0; i < dtElements.Count; i++)
                {
                    string label = dtElements[i].Text.Trim().Replace(":", "");
                    string value = ddElements[i].Text.Trim();

                    switch (label)
                    {
                        case "Sale Type":
                            rec.SaleType = value;
                            break;
                        case "Sale Date":
                            rec.SaleDate = value;
                            break;
                        case "Account Number":
                            rec.AccountNo = value;
                            break;
                        case "Adjudged Value":
                            rec.AdjudgedValue = value;
                            break;
                        case "Est. Minimum Bid":
                            rec.EstMinBid = value;
                            break;
                        case "Status":
                            rec.Status = value;
                            break;

                        case "Sale Number":
                            rec.SaleNumber = value;
                            break;
                        case "Book Number":
                            rec.BookNumber = value;
                            break;
                        case "Writ Number":
                            rec.WritNumber = value;
                            break;
                        case "Cause Number":
                            rec.CauseNumber = value;
                            break;
                        case "Court Number":
                            rec.CourtNumber = value;
                            break;
                        case "Precinct":
                            rec.Precinct = value;
                            break;
                        case "Case Style":
                            rec.CaseStyle = value;
                            break;
                        case "Judgment Date":
                            rec.JudgmentDate = value;
                            break;
                        case "Legal Description":
                            rec.LegalDescription = value.Replace(" less...", "");
                            break;
                        case "Property Type":
                            rec.PropertyType = value;
                            break;
                        case "Class Code":
                            rec.ClassCode = value;
                            break;
                        case "School District":
                            rec.SchoolDistrict = value;
                            break;
                        case "Struck Off Amount":
                            rec.StruckOffAmount = value;
                            break;
                        case "Struck Off Date":
                            rec.StruckOffDate = value;
                            break;
                        case "Sale Notes":
                            rec.SaleNotes = value;
                            break;


                    }
                }

                // 4️⃣ Add record to class-level list
                records.Add(rec);

                // 5️⃣ Close the modal
                var closeButton = driver.FindElement(By.CssSelector("button.close"));
                closeButton.Click();

                // Wait for modal to fully disappear
                Thread.Sleep(500);
            }

            catch (NoSuchElementException)
            {
                Console.WriteLine("More details or modal not found for this result.");
                continue;
            }

            //try
            //{
            //    Record record = new Record();
            //    // 1️⃣ Address
            //    record.County = (CountyState?.Split(',')[0] ?? "").Trim();
            //    record.State = (CountyState?.Contains(",") == true ? CountyState.Substring(CountyState.IndexOf(',') + 1).Trim() : "");
            //    var addressElement = result.FindElements(By.CssSelector("h3 a"));
            //    if (addressElement.Count > 0)
            //        record.Address = addressElement[0].Text;

            //    // 2️⃣ All <li> elements with data
            //    var liElements = result.FindElements(By.CssSelector("li.ng-binding, li.ng-scope"));



            //    foreach (var li in liElements)
            //    {
            //        string text = li.Text;

            //        if (text.StartsWith("Sale Date:"))
            //            record.SaleDate = text.Replace("Sale Date:", "").Trim();
            //        else if (text.StartsWith("Sale Type:"))
            //            record.SaleType = text.Replace("Sale Type:", "").Trim();
            //        else if (text.StartsWith("Adjudged value:"))
            //            record.AdjudgedValue = text.Replace("Adjudged value:", "").Trim();
            //        else if (text.StartsWith("Est. min. bid:"))
            //            record.EstMinBid = text.Replace("Est. min. bid:", "").Trim();
            //        else if (text.StartsWith("Status:"))
            //            record.Status = text.Replace("Status:", "").Trim();
            //        else if (text.StartsWith("Sale Number:"))
            //            record.SaleNumber = text.Replace("Sale Number:", "").Trim();
            //        else if (text.StartsWith("Precinct:"))
            //            record.Precint = text.Replace("Precinct:", "").Trim();
            //        else if (text.StartsWith("Cause Number:"))
            //            record.CauseNumber = text.Replace("Cause Number:", "").Trim();
            //    }

            //    record.DateTimeCaptured = System.DateTime.Now.ToString();

            //    Program.records.Add(record);
            //}
            //catch (NoSuchElementException)
            //{
            //    // Skip if some elements are missing
            //    continue;
            //}
        }
    }
}