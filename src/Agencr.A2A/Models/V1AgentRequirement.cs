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
/// Represents a requirement of an agent within an ecosystem, defining a dependency or condition necessary for the agent to function properly.
/// </summary>
[Description("Represents a requirement of an agent within an ecosystem, defining a dependency or condition necessary for the agent to function properly.")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(V1AgentIntegrationRequirement), V1AgentRequirementType.Integration)]
[DataContract]
public abstract record V1AgentRequirement
{

    /// <summary>
    /// Gets the requirement's type.
    /// </summary>
    [Description("The requirement's type.")]
    [IgnoreDataMember, JsonIgnore]
    public abstract string Type { get; }

}
