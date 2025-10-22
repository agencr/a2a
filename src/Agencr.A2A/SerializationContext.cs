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

namespace Agencr.A2A;

/// <summary>
/// Represents the A2A serialization context.
/// </summary>
[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = false, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, AllowOutOfOrderMetadataProperties = true)]
[JsonSerializable(typeof(V1AgentConfiguration))]
[JsonSerializable(typeof(V1AgentEcosystemExtension))]
[JsonSerializable(typeof(V1AgentIntegrationRequirement))]
[JsonSerializable(typeof(V1AgentIntegrationRequirementConfiguration))]
[JsonSerializable(typeof(V1AgentIntentReference))]
[JsonSerializable(typeof(V1AgentIntentsDefinition))]
[JsonSerializable(typeof(V1AgentRequirement))]
[JsonSerializable(typeof(V1EnvironmentVariableDestination))]
[JsonSerializable(typeof(V1SecretDestination))]
[JsonSerializable(typeof(V1ValueBinding))]
[JsonSerializable(typeof(V1ValueDestination))]
[JsonSerializable(typeof(V1WebhookConfiguration))]
[JsonSerializable(typeof(V1WebhookEndpointConfiguration))]
public partial class A2ASerializationContext : JsonSerializerContext { }
