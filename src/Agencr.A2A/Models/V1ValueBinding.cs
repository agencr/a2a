// Copyright © 2025-Present AgencR. All rights reserved.
//
// Licensed under the AgencR End User License Agreement (EULA).
// You may not use this file except in compliance with the License.
// A copy of the License is included with this distribution, and
// may also be obtained from AgencR upon request.
//
// Unless required by applicable law or agreed to in writing,
// software distributed under the License is provided on an
// "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND,
// either express or implied. See the EULA for the specific
// language governing permissions and limitations under the License.

using System.Text.Json.Nodes;

namespace Agencr.A2A.Models;

/// <summary>
/// Represents a binding of a value from a source to a destination.
/// </summary>
[Description("Represents a binding of a value from a source to a destination.")]
[DataContract]
public sealed record V1ValueBinding
{

    /// <summary>
    /// Gets the source path from which the value is extracted, if any.
    /// </summary>
    [Description("The source path from which the value is extracted, if any.")]
    [DataMember(Order = 1, Name = "from"), JsonPropertyOrder(1), JsonPropertyName("from")]
    public string? From { get; init; }

    /// <summary>
    /// Gets the constant value to use, if any, instead of extracting from a source path.
    /// </summary>
    [Description("The constant value to use, if any, instead of extracting from a source path.")]
    [DataMember(Order = 2, Name = "constant"), JsonPropertyOrder(2), JsonPropertyName("constant")]
    public JsonNode? Constant { get; init; }

    /// <summary>
    /// Gets the destination where the value is sent.
    /// </summary>
    [Description("The destination where the value is sent.")]
    [DataMember(Order = 3, Name = "to"), JsonPropertyOrder(3), JsonPropertyName("to")]
    public required V1ValueDestination To { get; init; }

    /// <summary>
    /// Gets a boolean indicating whether the binding is optional.
    /// </summary>
    [Description("A boolean indicating whether the binding is optional.")]
    [DataMember(Order = 4, Name = "optional"), JsonPropertyOrder(4), JsonPropertyName("optional")]
    public bool Optional { get; init; }

    /// <summary>
    /// Gets the default value to use, if any, if the source value is not found or is null.
    /// </summary>
    [Description("The default value to use, if any, if the source value is not found or is null.")]
    [DataMember(Order = 5, Name = "default"), JsonPropertyOrder(5), JsonPropertyName("default")]
    public JsonNode? Default { get; init; }

}
