namespace AutoValidator.Interfaces
{
    public interface IObjectValidator<T>
    {
        string ErrorMessage { get; }
        string PropName { get; }
        string FunctionDescription { get; }
        bool Validate(T obj);
        bool Validate(T obj, out string errorMessage);
    }
}
