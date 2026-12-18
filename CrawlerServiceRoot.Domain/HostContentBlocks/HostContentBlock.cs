using System;
using CrawlerServiceRoot.Domain.HostModels;

namespace CrawlerServiceRoot.Domain.HostContentBlocks;

//ჰოსტის გვერდებზე ნაპოვნი შინაარსის ბლოკი (მისი ტექსტის ჰეშით) და რამდენ გვერდზე შეგვხვდა.
//ბევრ გვერდზე განმეორებული ბლოკი საიტის შაბლონის ნაწილია (ავტორის ბიო, საავტორო უფლებები, გამოწერის ტექსტი)
//და გვერდის შინაარსში აღარ ითვლება
public sealed class HostContentBlock
{
    public int HostId { get; set; }
    public long BlockHash { get; set; }

    //რამდენ სხვადასხვა გვერდზე შეგვხვდა ეს ბლოკი (თითო გვერდი მხოლოდ პირველი ანალიზისას ითვლება)
    public int PagesCount { get; set; }

    public HostModel HostNavigation
    {
        get => field ?? throw new InvalidOperationException("Uninitialized property: " + nameof(HostNavigation));
        set;
    }
}
