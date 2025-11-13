
namespace SongClass
{
    class Song
    {
        private string _name;
        private string _author;
        private Song _prev;
        public void SetName(string name)
        {
            _name = name;
        }
        public void SetAuthor(string author)
        {
            _author = author;
        }
        public void SetPrev(Song prev)
        {
            _prev = prev;
        }
        public Song() {}
        public Song(string name, string author) : this(name, author, null) {}
        public Song(string name, string author, Song prev)
        {
            _name = name;
            _author = author;
            _prev = prev;
        }
        public string PrintInfo()
        {
            return $"{_name} — {_author}";
        }
        public override bool Equals(object obj)
        {
            if (obj is not Song other)
            {
                return false;   
            }
            return (_name==other._name)&&(_author==other._author);
        }
    }
}
