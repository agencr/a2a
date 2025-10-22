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
/// Represents the configuration of an agent, including its schema and any associated value bindings.
/// </summary>
[Description("Represents the configuration of an agent, including its schema and any associated value bindings.")]
[DataContract]
public sealed record V1AgentConfiguration
{

    /// <summary>
    /// Gets the JSON schema that defines the structure of the agent's configuration.
    /// </summary>
    [Description("The JSON schema that defines the structure of the agent's configuration.")]
    [Required]
    [DataMember(Order = 1, Name = "schema"), JsonPropertyOrder(1), JsonPropertyName("schema")]
    public required JsonSchema Schema { get; init; }

    /// <summary>
    /// Gets a collection of bindings, if any, used to map configuration parameters to specific values.
    /// </summary>
    [Description("A collection of bindings, if any, used to map configuration parameters to specific values.")]
    [DataMember(Order = 2, Name = "bindings"), JsonPropertyOrder(2), JsonPropertyName("bindings")]
    public IReadOnlyCollection<V1ValueBinding>? Bindings { get; init; }

}