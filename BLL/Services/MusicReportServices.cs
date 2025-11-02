using BLL.DTOs;
using DAL;
using System.Collections.Generic;

namespace BLL.Services
{
    public class MusicReportServices
    {
        // 🎧 1️⃣ Count how many songs exist per genre
        public static Dictionary<string, int> GetGenreSongCount()
        {
            var songs = DataAccessFactory.SongData().GetAll();
            var genreCount = new Dictionary<string, int>();

            foreach (var song in songs)
            {
                if (string.IsNullOrEmpty(song.Genre)) continue;

                if (genreCount.ContainsKey(song.Genre))
                    genreCount[song.Genre]++;
                else
                    genreCount[song.Genre] = 1;
            }

            return genreCount;
        }

        // 🎵 2️⃣ Total number of songs
        public static int GetTotalSongs()
        {
            var songs = DataAccessFactory.SongData().GetAll();
            return songs.Count;
        }

        // ⏱️ 3️⃣ Average song duration (in minutes)
        public static double GetAverageDuration()
        {
            var songs = DataAccessFactory.SongData().GetAll();
            if (songs.Count == 0) return 0;

            double totalDuration = 0;
            foreach (var s in songs)
            {
                totalDuration += s.Duration; // ✅ Updated: now using Duration
            }

            return totalDuration / songs.Count;
        }

        // 🔥 4️⃣ Get Top Played Songs (new feature)
        public static List<string> GetTopPlayedSongs(int top = 5)
        {
            var songs = DataAccessFactory.SongData().GetAll();

            // Sort manually (no lambda)
            for (int i = 0; i < songs.Count - 1; i++)
            {
                for (int j = i + 1; j < songs.Count; j++)
                {
                    if (songs[j].PlayCount > songs[i].PlayCount)
                    {
                        var temp = songs[i];
                        songs[i] = songs[j];
                        songs[j] = temp;
                    }
                }
            }

            // Return top N song titles
            var topSongs = new List<string>();
            int count = 0;
            foreach (var song in songs)
            {
                if (count >= top) break;
                topSongs.Add($"{song.Title} (Plays: {song.PlayCount})");
                count++;
            }

            return topSongs;
        }
    }
}
