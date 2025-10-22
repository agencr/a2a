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
/// Represents a secret destination.
/// </summary>
[Description("Represents a secret destination.")]
[DataContract]
public sealed record V1SecretDestination
    : V1ValueDestination
{

    /// <inheritdoc/>
    [IgnoreDataMember, JsonIgnore]
    public override string Type => V1ValueDestinationType.Secret;

    /// <summary>
    /// Gets the name of the secret to output the value to.
    /// </summary>
    [Description("The name of the secret to output the value to.")]
    [Required]
    [DataMember(Order = 2, Name = "name"), JsonPropertyOrder(2), JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Gets the key within the secret to output the value to.
    /// </summary>
    [Description("The key within the secret to output the value to.")]
    [Required]
    [DataMember(Order = 3, Name = "key"), JsonPropertyOrder(3), JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// Gets the path to mount the secret to.
    /// </summary>
    [Description("The path to mount the secret to.")]
    [Required]
    [DataMember(Order = 4, Name = "mountPath"), JsonPropertyOrder(4), JsonPropertyName("mountPath")]
    public required string MountPath { get; init; }

}
