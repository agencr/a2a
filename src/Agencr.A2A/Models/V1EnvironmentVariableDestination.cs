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

using System.ComponentModel.DataAnnotations;

namespace Agencr.A2A.Models;

/// <summary>
/// Represents an environment variable destination.
/// </summary>
[Description("Represents an environment variable destination.")]
[DataContract]
public sealed record V1EnvironmentVariableDestination
    : V1ValueDestination
{

    /// <inheritdoc/>
    [IgnoreDataMember, JsonIgnore]
    public override string Type => V1ValueDestinationType.EnvironmentVariable;

    /// <summary>
    /// Gets the name of the environment variable to output the value to.
    /// </summary>
    [Description("The name of the environment variable to output the value to.")]
    [Required]
    [DataMember(Order = 1, Name = "name"), JsonPropertyOrder(1), JsonPropertyName("name")]
    public required string Name { get; init; }

}