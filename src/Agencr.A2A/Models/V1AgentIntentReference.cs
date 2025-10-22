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
/// Represents a reference to an intent contract, used to declare which intent an agent produces or consumes.
/// </summary>
[Description("Represents a reference to an intent contract, used to declare which intent an agent produces or consumes.")]
[DataContract]
public record V1AgentIntentReference
{

    /// <summary>
    /// Gets the unique type identifier of the intent.
    /// </summary>
    [Description("The unique type identifier of the intent.")]
    [Required]
    [DataMember(Order = 1, Name = "type"), JsonPropertyOrder(1), JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// Gets the version selector of the intent schema being referenced. It may be a fixed semantic version or a range expression understood by the schema registry.
    /// </summary>
    [Description("The version selector of the intent schema being referenced. It may be a fixed semantic version or a range expression understood by the schema registry.")]
    [Required]
    [DataMember(Order = 2, Name = "version"), JsonPropertyOrder(2), JsonPropertyName("version")]
    public required string Version { get; init; }

    /// <inheritdoc/>
    public override string ToString() => $"{Type}@{Version}";

}