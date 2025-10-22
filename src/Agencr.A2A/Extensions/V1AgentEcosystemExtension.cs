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

namespace Agencr.A2A.Extensions;

/// <summary>
/// Represents an extension used to declare the contract of an agent, defining the intents it produces and consumes as well as any requirements necessary to fulfill its role within an A2A ecosystem.
/// </summary>
[Description("Represents an extension used to declare the contract of an agent, defining the intents it produces and consumes as well as any requirements necessary to fulfill its role within an A2A ecosystem.")]
[DataContract]
public sealed record V1AgentEcosystemExtension
{

    /// <summary>
    /// Gets the URI that identifies the A2A requirements extension.
    /// </summary>
    public static readonly Uri Uri = new(ExtensionsDefaults.BaseUri, "ecosystem/v1");

    /// <summary>
    /// Gets the definition of the agent's configuration, if any.
    /// </summary>
    [Description("The definition of the agent's configuration, if any.")]
    [DataMember(Order = 1, Name = "configuration"), JsonPropertyOrder(1), JsonPropertyName("configuration")]
    public V1AgentConfiguration? Configuration { get; init; }

    /// <summary>
    /// Gets a list containing the agent's requirements, if any.
    /// </summary>
    [Description("A list containing the agent's requirements, if any.")]
    [DataMember(Order = 2, Name = "requirements"), JsonPropertyOrder(2), JsonPropertyName("requirements")]
    public IReadOnlyCollection<V1AgentRequirement>? Requirements { get; init; }

    /// <summary>
    /// Gets the definition of the agent's intents, if any.
    /// </summary>
    [Description("The definition of the agent's intents, if any.")]
    [DataMember(Order = 3, Name = "intents"), JsonPropertyOrder(3), JsonPropertyName("intents")]
    public V1AgentIntentsDefinition? Intents { get; init; }

}