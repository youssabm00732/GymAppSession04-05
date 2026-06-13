using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Common
{
    // lw m3ndk4 ay value arg3halk 
    public record Result(bool Succsses , string? Error =null , ResultStatus Status = ResultStatus.Ok )
    {
        public static Result Ok() => new Result(true);
        public static Result Fail(string ErrorMessage , ResultStatus status = ResultStatus.Conflict) => new Result(false , ErrorMessage ,status);
        public static Result NotFound(string ErrorMessage ="Not Found" )  => new Result(false, ErrorMessage, ResultStatus.NotFound);
        public static Result Validation(string ErrorMessage ) => new Result(false, ErrorMessage, ResultStatus.ValidationFaild);
    }

    // lw 3ndk value arg3halk
    public record Result<T>(bool Succsses, T? Value, string? error = null, ResultStatus Status = ResultStatus.Ok)
    {
        public static Result<T> Ok(T value) => new(true, value);
        public static Result<T> Fail(string ErrorMessage, ResultStatus status = ResultStatus.Conflict) => new(false, default, ErrorMessage, status);
        public static Result<T> NotFound(string ErrorMessage = "Not Found") => new (false,default, ErrorMessage, ResultStatus.NotFound);
    }

    public enum ResultStatus
    {
        Ok , 
        NotFound , 
        Conflict ,
        ValidationFaild , 
        Forbidden
    }
}
