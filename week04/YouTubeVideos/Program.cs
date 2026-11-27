using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a list of videos
        List<Video> videos = new List<Video>();

        // Create videos
        Video video1 = new Video("C# Tutorial", "John James", 600);
        Video video2 = new Video("Python Basics", "Jane Osasu", 800);
        Video video3 = new Video("JavaScript for Beginners", "Mike Uware", 900);
        Video video4 = new Video("Java Fundamentals", "Iyonawan Agharese", 700);

        // Add comments to the first video
        video1.AddComment(new Comment("Alice", "Great tutorial!"));
        video1.AddComment(new Comment("Bob", "Very helpful, thanks!"));
        video1.AddComment(new Comment("Charlie", "I learned a lot from this video."));
        videos.Add(video1); // Add the first video to the list

        // Add comments to the second video
        video2.AddComment(new Comment("David", "This was a great introduction to Python."));
        video2.AddComment(new Comment("Eva", "I appreciate the clear explanations."));
        video2.AddComment(new Comment("Frank", "Looking forward to more Python tutorials."));
        video2.AddComment(new Comment("Titi", "Can you make a video on advanced topics?"));
        videos.Add(video2); // Add the second video to the list

        // Add comments to the third video
        video3.AddComment(new Comment("Grace", "This JavaScript tutorial is very informative."));
        video3.AddComment(new Comment("Henry", "I like the practical examples."));
        video3.AddComment(new Comment("Ivy", "Can you create a video on React?"));
        video3.AddComment(new Comment("Titi", "Are you taking one on one class?"));
        videos.Add(video3); // Add the third video to the list

        // Add comments to the fourth video
        video4.AddComment(new Comment("Anto", "Great overview of Java fundamentals."));
        video4.AddComment(new Comment("Kate", "The explanations are easy to follow."));
        video4.AddComment(new Comment("Nosa", "Looking forward to more Java content."));
        video4.AddComment(new Comment("Oghomwenor", "I your mum, I'm your biggest fan!")); // I don't have a mum 🥹 but she was my biggest fan in all i do 🥹
        videos.Add(video4); // Add the fourth video to the list

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLengthInSeconds()} seconds");
            Console.WriteLine($"Number of Comments: {video.GetNumberOfComments()}");
            Console.WriteLine("Comments:");
            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.GetName()}: {comment.GetText()}");
            }
            Console.WriteLine(); // Add an empty line between videos
        }
    }
    
}