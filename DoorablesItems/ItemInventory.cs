using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace DoorablesItems
{
    public class Item
    {
        public string Id { get; set; } = string.Empty;
        public string Picture {get; set;} = string.Empty;
        
        public required string Name { get; set; }
        public required string Nickname { get; set; }
        public required Container Container { get; set; }
        public required Rarity Rarity { get; set; }
        public required int Series { get; set; }
        public List<Ownership>? Owned { get; set; } = new List<Ownership>();

        public Item()
        {
        }

        [SetsRequiredMembers]
        public Item(string id, string picture, string name, string nickname, Container container, Rarity rarity, int series, List<Ownership> owned = null)
        {
            Id = id;
            Picture = picture;
            Name = name;
            Nickname = nickname;
            Container = container;
            Rarity = rarity;
            Series = series;
            Owned = owned ?? new List<Ownership>();
        }
    }
}
