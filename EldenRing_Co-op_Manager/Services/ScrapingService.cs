using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EldenRing_CO_OP_Manager.Services;

public static class ScrapingService
{
    private const string _version_URL = "https://github.com/LukeYui/EldenRingSeamlessCoopRelease/releases/latest"; // this URL seems to be a redirect to the latest release page
    private const string _zip_URL_base = "https://github.com/LukeYui/EldenRingSeamlessCoopRelease/releases/download/"; // base zip download URL. It will be used to build the actual zip url
    private static readonly HttpClient _httpClient = new HttpClient();


    // GetVersion
    /* Here, I viewed the source of the page returned from the URL mentioned above.
    * In the view-source, this tag uniquely identifies the latest ERSC version: <h1 data-view-component="true" class="d-inline mr-3">
    * Assuming the URL redirects to the latest release page, and the tag remains correct and unique...          
    */
    public static async Task<string?> GetLatestVersion() 
    {
        try
        {
            var response = await _httpClient.GetAsync(_version_URL);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();

            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);

            var h1Node = doc.DocumentNode.SelectSingleNode("//h1[@data-view-component='true' and contains(@class, 'd-inline')]");
            return h1Node?.InnerText.Trim();
        }
        catch(Exception ex)
        {
            LoggingService.Log(ex.Message);
            return null;
        }
    }

    // DownloadZip
    /* Attempts to download ERSC.zip */
    public static async Task<byte[]?> DownloadZip() 
    {
        try
        {
            var zipUrl = await BuildZipURL();
            if (zipUrl == null)
                throw new Exception();

            return await _httpClient.GetByteArrayAsync(zipUrl);
        }
        catch(Exception ex)
        {
            LoggingService.Log(ex.Message);
            return null;
        }
    }

    // BuildZipURL
    /* This function builds the URL for downloading the latest ersc.zip */
    private static async Task<string?> BuildZipURL() 
    {
        var version = await GetLatestVersion();
        
        if (version == null)
            return null;

        // Extract the version like "v1.2.3"
        var match = Regex.Match(version, @"v\d+\.\d+\.\d+");
        if (match.Success == false)
            return null;

        return $"{_zip_URL_base}{match.Value}/ersc.zip";
    }
}
