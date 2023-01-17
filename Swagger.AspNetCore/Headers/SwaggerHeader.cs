using System.ComponentModel.DataAnnotations;

namespace Sidetrade.Foundation.Swagger.Headers
{
    /// <summary>
    /// Header properties.
    /// </summary>
    public class SwaggerHeader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name">Name.</param>
        /// <param name="description">Description.</param>
        /// <param name="type">Type</param>
        public SwaggerHeader(string name, string description, string type)
            => (Name, Description, Type) = (name, description, type);


        /// <summary>
        /// Header name.
        /// </summary>
        [Required]
        public string Name { get; init; }

        /// <summary>
        /// Header descriptive text.
        /// </summary>        
        public string Description { get; init; }

        /// <summary>
        /// The type of header. Examples include integer, string boolean.
        /// </summary>
        [Required]
        public string Type { get; init; }
    }
}
