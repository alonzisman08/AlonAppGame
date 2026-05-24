using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlonAppGame.Models
{
    public class Trip
    {
        // מזהה ייחודי מ-Firebase
        public string? Uid { get; set; }

        // שם הטיול
        public string? Name { get; set; }

        // אזורים: צפון, מרכז, דרום (אפשר יותר מאחד)
        public List<string> Regions { get; set; } = new();

        // עונות: קיץ, חורף, אביב, סתיו, כל השנה (אפשר יותר מאחד)
        public List<string> Seasons { get; set; } = new();

        // טווחי אורך מסלול: 0-5, 5-10, 10-20, 20+ (אפשר יותר מאחד)
        public List<string> TrailLengthRanges { get; set; } = new();

        // טווחי משך הטיול: 1-3 שעות, 3-5, 5-8, יותר מיום (אפשר יותר מאחד)
        public List<string> DurationRanges { get; set; } = new();

        // האם יש מקור מים (מעיין/בריכה)
        public bool HasWater { get; set; }

        // רמות קושי: קל, בינוני, קשה, למיטיבי לכת (אפשר יותר מאחד)
        public List<string> DifficultyLevels { get; set; } = new();
    }
}
