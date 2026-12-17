// ReSharper disable CollectionNeverUpdated.Global

using System;
using System.Collections.Generic;
using CrawlerServiceRoot.Domain.ContentsAnalysis;
using CrawlerServiceRoot.Domain.ExtensionModels;
using CrawlerServiceRoot.Domain.HostModels;
using CrawlerServiceRoot.Domain.PseudoFolders;
using CrawlerServiceRoot.Domain.SchemeModels;
using CrawlerServiceRoot.Domain.TermsByUrls;
using CrawlerServiceRoot.Domain.UrlGraphNodes;

namespace CrawlerServiceRoot.Domain.UrlModels;

public sealed class UrlModel
{
    public int UrlId { get; set; }
    public required string UrlName { get; set; }
    public int HostId { get; set; }
    public int ExtensionId { get; set; }
    public int SchemeId { get; set; }
    public int UrlHashCode { get; set; }
    public bool IsSiteMap { get; set; }

    public bool IsAllowed { get; set; }

    //ფსევდოფოლდერი, რომელშიც ეს ბმული დევს
    public int? PseudoFolderId { get; set; }

    //გვერდზე ბოლო ანალიზისას დათვლილი ქართული სიტყვების რაოდენობა (null - ჯერ არ დათვლილა)
    public int? WordsCount { get; set; }

    //გვერდის ხარისხის მეტრიკები ბოლო ანალიზიდან (null - ჯერ არ დათვლილა).
    //შინაარსის ბლოკი არის გვერდის ტექსტური ბლოკი (პარაგრაფი, სიის ელემენტი...), რომელიც ნავიგაციაში,
    //სათაურში, ფუტერში ან გვერდით პანელში არ დევს, საკმარისად გრძელია, ძირითადად ქართულია,
    //ბმულები ცოტა აქვს და წინადადების დამამთავრებელ ნიშანს შეიცავს

    //ყველა ხილული სიტყვა (ქართული და უცხო, ნავიგაციისა და ბმულების ჩათვლით)
    public int? TotalWordsCount { get; set; }

    //ბმულების (a ტეგის) ტექსტში მოქცეული სიტყვები
    public int? LinkWordsCount { get; set; }

    //ქართული სიტყვები მხოლოდ შინაარსის ბლოკებში
    public int? ContentWordsCount { get; set; }

    //განსხვავებული ქართული სიტყვები შინაარსის ბლოკებში
    public int? ContentUniqueWordsCount { get; set; }

    //წინადადების დამამთავრებელი ნიშნების რაოდენობა შინაარსის ბლოკებში
    public int? ContentSentencesCount { get; set; }

    public PseudoFolder? PseudoFolderNavigation { get; set; }

    public HostModel HostNavigation
    {
        get => field ?? throw new InvalidOperationException("Uninitialized property: " + nameof(HostNavigation));
        init;
    }

    public ExtensionModel ExtensionNavigation
    {
        get => field ?? throw new InvalidOperationException("Uninitialized property: " + nameof(ExtensionNavigation));
        init;
    }

    public SchemeModel SchemeNavigation
    {
        get => field ?? throw new InvalidOperationException("Uninitialized property: " + nameof(SchemeNavigation));
        init;
    }

    public ICollection<UrlGraphNode> UrlGraphNodesFrom { get; init; } = new HashSet<UrlGraphNode>();
    public ICollection<UrlGraphNode> UrlGraphNodesGot { get; init; } = new HashSet<UrlGraphNode>();
    public ICollection<TermByUrl> TermsByUrls { get; init; } = new HashSet<TermByUrl>();
    public ICollection<ContentAnalysis> ContentsAnalysis { get; init; } = new HashSet<ContentAnalysis>();
}
