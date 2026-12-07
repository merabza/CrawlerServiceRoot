// ReSharper disable CollectionNeverUpdated.Global

using System;
using System.Collections.Generic;
using CrawlerServiceRoot.Domain.HostModels;
using CrawlerServiceRoot.Domain.SchemeModels;
using CrawlerServiceRoot.Domain.UrlModels;

namespace CrawlerServiceRoot.Domain.PseudoFolders;

//ფსევდოფოლდერი არის ბმულის ბილიკის ნაწილი ბოლო "/"-მდე (მაგ. https://site.ge/news/),
//ძირეული ფსევდოფოლდერი (FolderPath = "/") კი საიტის ძირი მისამართია.
//ფსევდოფოლდერი რეიტინგისთვის ინახება და თავისთავად არ იქაჩება, თუ ბმულად არ არსებობს
public sealed class PseudoFolder
{
    public int PfId { get; set; }
    public int? ParentPseudoFolderId { get; set; }
    public int SchemeId { get; set; }
    public int HostId { get; set; }
    public required string FolderPath { get; set; }
    public int FolderHashCode { get; set; }

    //ამ ფსევდოფოლდერსა და მის ქვეფოლდერებში დათვლილი გვერდების ქართული სიტყვების ჯამი
    public long WordsCount { get; set; }

    //ამ ფსევდოფოლდერსა და მის ქვეფოლდერებში იმ გვერდების რაოდენობა, რომლებზეც სიტყვები დაითვალა
    public int PagesCount { get; set; }

    public PseudoFolder? ParentPseudoFolderNavigation { get; set; }

    public SchemeModel SchemeNavigation
    {
        get => field ?? throw new InvalidOperationException("Uninitialized property: " + nameof(SchemeNavigation));
        set;
    }

    public HostModel HostNavigation
    {
        get => field ?? throw new InvalidOperationException("Uninitialized property: " + nameof(HostNavigation));
        set;
    }

    public ICollection<PseudoFolder> ChildPseudoFolders { get; init; } = new HashSet<PseudoFolder>();
    public ICollection<UrlModel> Urls { get; init; } = new HashSet<UrlModel>();
}
