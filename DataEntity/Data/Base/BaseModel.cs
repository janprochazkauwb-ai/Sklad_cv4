using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.Data.Base
{
    public abstract class BaseModel : IDataErrorInfo
    {
        #region "validace"

        string IDataErrorInfo.Error
        {
            get
            {
                throw new NotSupportedException("IDataErrorInfo.error is not supported," +
                    " use IDataErrorInfo.this[propertyName] instead");
            }
        }
        string IDataErrorInfo.this[string propertyName] => OnValidate(propertyName);

        protected virtual string OnValidate(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentNullException("invalid property name", propertyName);
            }

            string error = String.Empty;



            var value = this.GetType().GetProperty(propertyName)?.GetValue(this, null);
            var results = new List<ValidationResult>(1);
            var context = new ValidationContext(this) { MemberName = propertyName };

            var result = Validator.TryValidateProperty(value, context, results);

            if (!result)
            {
                var validationResult = results.First();
                error = validationResult.ErrorMessage ?? String.Empty;
            }

            return error;
        }

        #endregion

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public DateTime DatumVytvoreni { get; set; } = DateTime.Now;



    }
}