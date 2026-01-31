using System;
using System.Collections.Generic;

namespace BlogSystem
{
    
    public interface IRateable
    {
        void Rate(int score);
        double GetAverageRating();
    }

    public interface IModeratable
    {
        bool IsModerated { get; }
        void Moderate(bool approved);
    }

    public interface ITaggable
    {
        void AddTag(string tag);
        List<string> GetTags();
    }

    public interface ICommentable
    {
        void AddComment(string comment);
        List<string> GetComments();
    }

    
    public abstract class Publication : IRateable, IModeratable, ITaggable
    {
        public string Title { get; protected set; }
        public string Author { get; protected set; }
        public DateTime PublishDate { get; protected set; }
        public string Content { get; protected set; }

        private List<int> ratings = new List<int>();
        private List<string> tags = new List<string>();
        private bool isModerated = false;

        protected Publication(string title, string author, string content)
        {
            Title = title;
            Author = author;
            Content = content;
            PublishDate = DateTime.Now;
        }

        
        public void Rate(int score)
        {
            if (score < 1 || score > 5)
                throw new ArgumentException("Рейтинг должен быть от 1 до 5");
            ratings.Add(score);
        }

        public double GetAverageRating()
        {
            if (ratings.Count == 0) return 0;
            double sum = 0;
            foreach (var rating in ratings) sum += rating;
            return sum / ratings.Count;
        }

        
        public bool IsModerated => isModerated;

        public void Moderate(bool approved)
        {
            isModerated = approved;
            Console.WriteLine($"Модерация публикации '{Title}': {(approved ? "одобрена" : "отклонена")}");
        }

        
        public void AddTag(string tag)
        {
            if (!tags.Contains(tag))
                tags.Add(tag);
        }

        public List<string> GetTags() => new List<string>(tags);

        
        public abstract void Display();
    }

    
    public class BlogArticle : Publication, ICommentable
    {
        private List<string> comments = new List<string>();
        public string Category { get; private set; }

        public BlogArticle(string title, string author, string content, string category)
            : base(title, author, content)
        {
            Category = category;
        }

        
        public void AddComment(string comment)
        {
            comments.Add(comment);
            Console.WriteLine($"Добавлен комментарий к статье '{Title}': {comment}");
        }

        public List<string> GetComments() => new List<string>(comments);

        public override void Display()
        {
            Console.WriteLine($"=== Статья блога ===");
            Console.WriteLine($"Заголовок: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Категория: {Category}");
            Console.WriteLine($"Дата: {PublishDate}");
            Console.WriteLine($"Рейтинг: {GetAverageRating():F1}");
            Console.WriteLine($"Теги: {string.Join(", ", GetTags())}");
            Console.WriteLine($"Содержание: {Content.Substring(0, Math.Min(100, Content.Length))}...");
            Console.WriteLine($"Комментарии: {comments.Count}\n");
        }
    }

    public class NewsPost : Publication
    {
        public string Source { get; private set; }
        public bool IsBreakingNews { get; private set; }

        public NewsPost(string title, string author, string content, string source, bool isBreakingNews)
            : base(title, author, content)
        {
            Source = source;
            IsBreakingNews = isBreakingNews;
        }

        public override void Display()
        {
            Console.WriteLine($"=== Новость ===");
            Console.WriteLine($"{(IsBreakingNews ? "🚨 СРОЧНАЯ НОВОСТЬ 🚨" : "")}");
            Console.WriteLine($"Заголовок: {Title}");
            Console.WriteLine($"Источник: {Source}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Дата: {PublishDate}");
            Console.WriteLine($"Рейтинг: {GetAverageRating():F1}");
            Console.WriteLine($"Теги: {string.Join(", ", GetTags())}");
            Console.WriteLine($"Содержание: {Content.Substring(0, Math.Min(150, Content.Length))}...\n");
        }
    }

    public class Podcast : Publication, ICommentable
    {
        public string AudioUrl { get; private set; }
        public TimeSpan Duration { get; private set; }
        private List<string> comments = new List<string>();

        public Podcast(string title, string author, string description, string audioUrl, TimeSpan duration)
            : base(title, author, description)
        {
            AudioUrl = audioUrl;
            Duration = duration;
        }

        
        public void AddComment(string comment)
        {
            comments.Add(comment);
            Console.WriteLine($"Добавлен комментарий к подкасту '{Title}': {comment}");
        }

        public List<string> GetComments() => new List<string>(comments);

        public override void Display()
        {
            Console.WriteLine($"=== Подкаст ===");
            Console.WriteLine($"Заголовок: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Длительность: {Duration:mm\\:ss}");
            Console.WriteLine($"Аудио: {AudioUrl}");
            Console.WriteLine($"Рейтинг: {GetAverageRating():F1}");
            Console.WriteLine($"Теги: {string.Join(", ", GetTags())}");
            Console.WriteLine($"Описание: {Content.Substring(0, Math.Min(80, Content.Length))}...");
            Console.WriteLine($"Комментарии: {comments.Count}\n");
        }
    }

    public class VideoPost : Publication, ICommentable
    {
        public string VideoUrl { get; private set; }
        public string ThumbnailUrl { get; private set; }
        private List<string> comments = new List<string>();

        public VideoPost(string title, string author, string description, string videoUrl, string thumbnailUrl)
            : base(title, author, description)
        {
            VideoUrl = videoUrl;
            ThumbnailUrl = thumbnailUrl;
        }

        public void AddComment(string comment)
        {
            comments.Add(comment);
            Console.WriteLine($"Добавлен комментарий к видео '{Title}': {comment}");
        }

        public List<string> GetComments() => new List<string>(comments);

        public override void Display()
        {
            Console.WriteLine($"=== Видео ===");
            Console.WriteLine($"Заголовок: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Видео: {VideoUrl}");
            Console.WriteLine($"Превью: {ThumbnailUrl}");
            Console.WriteLine($"Рейтинг: {GetAverageRating():F1}");
            Console.WriteLine($"Теги: {string.Join(", ", GetTags())}");
            Console.WriteLine($"Описание: {Content.Substring(0, Math.Min(120, Content.Length))}...");
            Console.WriteLine($"Комментарии: {comments.Count}\n");
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            // Создание объектов
            Publication article = new BlogArticle(
                "Введение в ООП на C#",
                "Иван Петров",
                "Объектно-ориентированное программирование — это парадигма программирования...",
                "Программирование"
            );

            Publication news = new NewsPost(
                "Новый рекорд температуры",
                "Мария Сидорова",
                "Сегодня был установлен новый температурный рекорд за всю историю наблюдений...",
                "Метеослужба",
                true
            );

            Publication podcast = new Podcast(
                "Подкаст о разработке игр",
                "Алексей Геймдев",
                "Обсуждаем современные игровые движки и инструменты разработки...",
                "http://example.com/podcast.mp3",
                TimeSpan.FromMinutes(45)
            );

            Publication video = new VideoPost(
                "Урок по Unity для начинающих",
                "Анна Разработчик",
                "В этом уроке мы создадим простую 2D игру с нуля...",
                "http://example.com/video.mp4",
                "http://example.com/thumb.jpg"
            );

            
            List<Publication> publications = new List<Publication> { article, news, podcast, video };

            
            foreach (var pub in publications)
            {
                
                pub.Rate(4);
                pub.Rate(5);
                pub.Rate(3);

                
                pub.AddTag("C#");
                pub.AddTag("ООП");
                if (pub is BlogArticle) pub.AddTag("Программирование");
                if (pub is NewsPost) pub.AddTag("Новости");

                
                pub.Moderate(true);
            }

            
            foreach (var pub in publications)
            {
                if (pub is ICommentable commentable)
                {
                    commentable.AddComment("Отличная публикация!");
                    commentable.AddComment("Спасибо за информацию");
                }
            }

            
            Console.WriteLine("=== ВСЕ ПУБЛИКАЦИИ ===\n");
            foreach (var pub in publications)
            {
                pub.Display();
            }

            
            Console.WriteLine("=== ДОПОЛНИТЕЛЬНАЯ ИНФОРМАЦИЯ ===");
            Console.WriteLine($"Статья отмодерирована: {article.IsModerated}");
            Console.WriteLine($"Средний рейтинг новости: {news.GetAverageRating():F1}");
            Console.WriteLine($"Теги подкаста: {string.Join(", ", podcast.GetTags())}");

            if (video is VideoPost vp)
            {
                Console.WriteLine($"URL видео: {vp.VideoUrl}");
            }
        }
    }
}