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

namespace Agencr.A2A.Models;

/// <summary>
/// Represents an object used to define the intents an agent produces or consumes withing an A2A ecosystem.
/// </summary>
[Description("Represents an object used to define the intents an agent produces or consumes withing an A2A ecosystem.")]
[DataContract]
public sealed record V1AgentIntentsDefinition
{

    /// <summary>
    /// Gets a collection of intents produced by the agent, if any.
    /// </summary>
    [Description("A collection of intents produced by the agent, if any.")]
    [DataMember(Order = 1, Name = "produced"), JsonPropertyOrder(1), JsonPropertyName("produced")]
    public IReadOnlyCollection<V1AgentIntentReference>? Produced { get; init; }

    /// <summary>
    /// Gets a collection of intents consumed by the agent, if any.
    /// </summary>
    [Description("A collection of intents consumed by the agent, if any.")]
    [DataMember(Order = 2, Name = "consumed"), JsonPropertyOrder(2), JsonPropertyName("consumed")]
    public IReadOnlyCollection<V1AgentIntentReference>? Consumed { get; init; }

}
