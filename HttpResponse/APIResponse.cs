namespace GFY_GymForYou.HttpResponse
{
    public class APIResponse<T>
    {
        public string Code { get; set; }

        public T Result { get; set; }
    }
}
