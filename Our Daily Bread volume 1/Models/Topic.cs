using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Our_Daily_Bread_volume_1
{
    public class Topic
    {
        public string topicIcon { get; set; }
        public string topicTitle { get; set; }
        public string topicMonth { get; set; }
    }

    public class TopicManager
    {
        public static List<Topic> GetTopics()
        {
            var topics = new List<Topic>();

            topics.Add(new Topic { topicIcon = "Assets/beautiful.jpg", topicMonth = "January 1 to 7", topicTitle = "Creation and God's Power" });
            topics.Add(new Topic { topicIcon = "Assets/coast.jpg", topicMonth = "January 8 to 14", topicTitle = "Sin" });

            return topics;
        }

    }
}
