using Microsoft.Extensions.Logging;
using Shared.MCP.Models;
using Shared.MCP.Interfaces;

namespace MCP.Processor.Services;

/// <summary>
/// MCP prompt provider for processor-related prompts
/// </summary>
public class ProcessorPromptProvider : IMcpPromptProvider
{
    private readonly ILogger<ProcessorPromptProvider> _logger;

    public ProcessorPromptProvider(ILogger<ProcessorPromptProvider> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Lists all available processor prompts
    /// </summary>
    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Listing processor prompts");

        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-processor",
                Description = "Analyze a processor's implementation, schema compatibility, and performance characteristics",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "processor_id",
                        Description = "The processor ID to analyze",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "composite_key",
                        Description = "The processor composite key (version_name) to analyze",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "include_schemas",
                        Description = "Whether to include input/output schema analysis",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "compare-processors",
                Description = "Compare multiple processors for compatibility, performance, and implementation differences",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "processor_ids",
                        Description = "Comma-separated list of processor IDs to compare",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "comparison_criteria",
                        Description = "Specific criteria to focus on (schemas, implementation, performance)",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "validate-processor-implementation",
                Description = "Validate a processor's implementation hash and check for integrity issues",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "implementation_hash",
                        Description = "The implementation hash to validate",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "expected_version",
                        Description = "Expected processor version for validation",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "suggest-processor-improvements",
                Description = "Analyze a processor and suggest improvements for performance, maintainability, or compatibility",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "processor_id",
                        Description = "The processor ID to analyze for improvements",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "composite_key",
                        Description = "The processor composite key to analyze for improvements",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "focus_area",
                        Description = "Specific area to focus on (performance, schemas, implementation)",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "processor-schema-compatibility",
                Description = "Analyze processor compatibility with input/output schemas and suggest schema mappings",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "input_schema_id",
                        Description = "Input schema ID to check compatibility",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "output_schema_id",
                        Description = "Output schema ID to check compatibility",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "processor_version",
                        Description = "Specific processor version to analyze",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "processor-migration-plan",
                Description = "Create a migration plan for upgrading processors or changing their schema dependencies",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "source_version",
                        Description = "Current processor version to migrate from",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "target_version",
                        Description = "Target processor version to migrate to",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "migration_scope",
                        Description = "Scope of migration (implementation, schemas, both)",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "processor-performance-analysis",
                Description = "Analyze processor performance characteristics and identify bottlenecks",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "processor_name",
                        Description = "Processor name to analyze performance for",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "version_range",
                        Description = "Version range to analyze (e.g., 'v1.0-v2.0')",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "performance_metrics",
                        Description = "Specific metrics to focus on (throughput, latency, memory)",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "processor-troubleshooting",
                Description = "Troubleshoot processor issues including implementation errors, schema mismatches, and runtime problems",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "processor_id",
                        Description = "Processor ID experiencing issues",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "error_description",
                        Description = "Description of the error or issue",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "troubleshooting_scope",
                        Description = "Scope of troubleshooting (implementation, schemas, runtime)",
                        Required = false
                    }
                }
            }
        };

        return Task.FromResult(new ListPromptsResponse { Prompts = prompts });
    }

    /// <summary>
    /// Gets a specific processor prompt
    /// </summary>
    public Task<GetPromptResponse> GetPromptAsync(GetPromptRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Getting processor prompt: {Name}", request.Name);

            var promptText = request.Name switch
            {
                "analyze-processor" => GetAnalyzeProcessorPrompt(request.Arguments),
                "compare-processors" => GetCompareProcessorsPrompt(request.Arguments),
                "validate-processor-implementation" => GetValidateProcessorImplementationPrompt(request.Arguments),
                "suggest-processor-improvements" => GetSuggestProcessorImprovementsPrompt(request.Arguments),
                "processor-schema-compatibility" => GetProcessorSchemaCompatibilityPrompt(request.Arguments),
                "processor-migration-plan" => GetProcessorMigrationPlanPrompt(request.Arguments),
                "processor-performance-analysis" => GetProcessorPerformanceAnalysisPrompt(request.Arguments),
                "processor-troubleshooting" => GetProcessorTroubleshootingPrompt(request.Arguments),
                _ => throw new ArgumentException($"Unknown prompt: {request.Name}")
            };

            return Task.FromResult(new GetPromptResponse
            {
                Description = $"Processor prompt: {request.Name}",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = promptText
                        }
                    }
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting processor prompt: {Name}", request.Name);
            return Task.FromResult(new GetPromptResponse
            {
                Description = $"Error getting prompt: {request.Name}",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"Error: {ex.Message}"
                        }
                    }
                }
            });
        }
    }

    /// <summary>
    /// Checks if a prompt exists
    /// </summary>
    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validPrompts = new[] {
            "analyze-processor", "compare-processors", "validate-processor-implementation", "suggest-processor-improvements",
            "processor-schema-compatibility", "processor-migration-plan", "processor-performance-analysis", "processor-troubleshooting"
        };
        return Task.FromResult(validPrompts.Contains(name));
    }

    private string GetAnalyzeProcessorPrompt(Dictionary<string, object>? arguments)
    {
        var processorId = arguments?.GetValueOrDefault("processor_id")?.ToString();
        var compositeKey = arguments?.GetValueOrDefault("composite_key")?.ToString();
        var includeSchemas = arguments?.GetValueOrDefault("include_schemas")?.ToString();

        var identifier = !string.IsNullOrEmpty(processorId) ? $"ID {processorId}" : 
                        !string.IsNullOrEmpty(compositeKey) ? $"composite key {compositeKey}" : "the specified processor";

        return $@"Please analyze the processor with {identifier} and provide a comprehensive analysis including:

1. **Processor Overview**
   - Version and name information
   - Implementation hash validation
   - Creation and update timestamps

2. **Schema Analysis** {(includeSchemas?.ToLower() == "true" ? "(Detailed)" : "(Summary)")}
   - Input schema compatibility and requirements
   - Output schema structure and validation
   - Schema version compatibility

3. **Implementation Analysis**
   - Implementation hash integrity
   - Version consistency checks
   - Potential compatibility issues

4. **Performance Characteristics**
   - Expected processing capabilities
   - Resource requirements
   - Scalability considerations

5. **Recommendations**
   - Optimization opportunities
   - Compatibility improvements
   - Maintenance suggestions

Please use the available processor tools to gather the necessary information and provide actionable insights.";
    }

    private string GetCompareProcessorsPrompt(Dictionary<string, object>? arguments)
    {
        var processorIds = arguments?.GetValueOrDefault("processor_ids")?.ToString() ?? "";
        var comparisonCriteria = arguments?.GetValueOrDefault("comparison_criteria")?.ToString();

        return $@"Please compare the processors with IDs: {processorIds}

Focus on the following comparison criteria: {comparisonCriteria ?? "all aspects"}

Provide a detailed comparison including:

1. **Basic Information Comparison**
   - Versions and names
   - Creation and update dates
   - Implementation hashes

2. **Schema Compatibility Analysis**
   - Input schema differences
   - Output schema variations
   - Cross-compatibility assessment

3. **Implementation Differences**
   - Hash comparison and validation
   - Version compatibility matrix
   - Breaking changes identification

4. **Performance Comparison**
   - Expected performance characteristics
   - Resource usage differences
   - Scalability comparison

5. **Migration Considerations**
   - Upgrade paths between versions
   - Compatibility requirements
   - Risk assessment

6. **Recommendations**
   - Best processor for specific use cases
   - Migration strategies
   - Optimization opportunities

Use the processor tools to gather detailed information about each processor and provide a comprehensive comparison matrix.";
    }

    private string GetValidateProcessorImplementationPrompt(Dictionary<string, object>? arguments)
    {
        var implementationHash = arguments?.GetValueOrDefault("implementation_hash")?.ToString() ?? "";
        var expectedVersion = arguments?.GetValueOrDefault("expected_version")?.ToString();

        return $@"Please validate the processor implementation hash: {implementationHash}

{(!string.IsNullOrEmpty(expectedVersion) ? $"Expected version: {expectedVersion}" : "")}

Perform the following validation steps:

1. **Hash Validation**
   - Verify implementation hash format and integrity
   - Check hash against known valid implementations
   - Validate cryptographic properties

2. **Version Consistency**
   - Compare with expected version if provided
   - Check for version-hash compatibility
   - Identify any version mismatches

3. **Implementation Analysis**
   - Assess implementation completeness
   - Check for known security issues
   - Validate against implementation standards

4. **Compatibility Assessment**
   - Schema compatibility validation
   - Runtime compatibility checks
   - Dependency validation

5. **Security Analysis**
   - Hash integrity verification
   - Implementation security assessment
   - Vulnerability scanning

6. **Recommendations**
   - Validation results summary
   - Required actions if issues found
   - Best practices for implementation management

Use the validate-processor tool and provide a comprehensive validation report with clear pass/fail status and actionable recommendations.";
    }

    private string GetSuggestProcessorImprovementsPrompt(Dictionary<string, object>? arguments)
    {
        var processorId = arguments?.GetValueOrDefault("processor_id")?.ToString();
        var compositeKey = arguments?.GetValueOrDefault("composite_key")?.ToString();
        var focusArea = arguments?.GetValueOrDefault("focus_area")?.ToString();

        var identifier = !string.IsNullOrEmpty(processorId) ? $"ID {processorId}" : 
                        !string.IsNullOrEmpty(compositeKey) ? $"composite key {compositeKey}" : "the specified processor";

        return $@"Please analyze the processor with {identifier} and suggest improvements.

{(!string.IsNullOrEmpty(focusArea) ? $"Focus specifically on: {focusArea}" : "Analyze all aspects for improvement opportunities.")}

Provide improvement suggestions in the following areas:

1. **Performance Optimization**
   - Processing efficiency improvements
   - Resource utilization optimization
   - Scalability enhancements

2. **Schema Optimization**
   - Input/output schema improvements
   - Schema version compatibility
   - Data validation enhancements

3. **Implementation Quality**
   - Code quality improvements
   - Implementation hash optimization
   - Security enhancements

4. **Maintainability**
   - Documentation improvements
   - Version management optimization
   - Testing and validation enhancements

5. **Compatibility**
   - Cross-version compatibility
   - Schema compatibility improvements
   - Runtime compatibility enhancements

6. **Monitoring and Observability**
   - Performance monitoring suggestions
   - Error handling improvements
   - Logging and debugging enhancements

For each suggestion, provide:
- Current state analysis
- Specific improvement recommendations
- Implementation priority (High/Medium/Low)
- Expected benefits
- Implementation effort estimation

Use the processor tools to gather current processor information and provide actionable, prioritized improvement recommendations.";
    }

    private string GetProcessorSchemaCompatibilityPrompt(Dictionary<string, object>? arguments)
    {
        var inputSchemaId = arguments?.GetValueOrDefault("input_schema_id")?.ToString();
        var outputSchemaId = arguments?.GetValueOrDefault("output_schema_id")?.ToString();
        var processorVersion = arguments?.GetValueOrDefault("processor_version")?.ToString();

        return $@"Please analyze processor schema compatibility for:
{(!string.IsNullOrEmpty(inputSchemaId) ? $"Input Schema ID: {inputSchemaId}" : "")}
{(!string.IsNullOrEmpty(outputSchemaId) ? $"Output Schema ID: {outputSchemaId}" : "")}
{(!string.IsNullOrEmpty(processorVersion) ? $"Processor Version: {processorVersion}" : "")}

Perform the following compatibility analysis:

1. **Schema Compatibility Matrix**
   - Input schema compatibility across processor versions
   - Output schema compatibility assessment
   - Cross-version schema mapping

2. **Processor-Schema Matching**
   - Find processors compatible with specified schemas
   - Identify optimal processor-schema combinations
   - Assess compatibility scores

3. **Schema Evolution Analysis**
   - Schema version compatibility tracking
   - Breaking changes identification
   - Migration path analysis

4. **Data Flow Validation**
   - Input-output data flow validation
   - Schema transformation requirements
   - Data integrity assessment

5. **Performance Impact**
   - Schema complexity impact on processing
   - Optimization opportunities
   - Resource usage implications

6. **Recommendations**
   - Best processor-schema combinations
   - Schema upgrade recommendations
   - Compatibility improvement suggestions

Use the processor and schema tools to gather comprehensive compatibility information and provide detailed compatibility matrices and recommendations.";
    }

    private string GetProcessorMigrationPlanPrompt(Dictionary<string, object>? arguments)
    {
        var sourceVersion = arguments?.GetValueOrDefault("source_version")?.ToString() ?? "";
        var targetVersion = arguments?.GetValueOrDefault("target_version")?.ToString() ?? "";
        var migrationScope = arguments?.GetValueOrDefault("migration_scope")?.ToString();

        return $@"Please create a comprehensive migration plan for processor upgrade:

**Migration Details:**
- Source Version: {sourceVersion}
- Target Version: {targetVersion}
- Migration Scope: {migrationScope ?? "full migration"}

Create a detailed migration plan including:

1. **Pre-Migration Analysis**
   - Current processor assessment
   - Target processor evaluation
   - Compatibility gap analysis
   - Risk assessment

2. **Migration Strategy**
   - Step-by-step migration approach
   - Rollback strategy
   - Testing requirements
   - Validation checkpoints

3. **Schema Migration**
   - Input schema compatibility
   - Output schema changes
   - Data transformation requirements
   - Schema validation updates

4. **Implementation Migration**
   - Implementation hash changes
   - Code compatibility assessment
   - Dependency updates
   - Configuration changes

5. **Testing Plan**
   - Unit testing requirements
   - Integration testing strategy
   - Performance testing plan
   - Validation criteria

6. **Deployment Strategy**
   - Phased deployment approach
   - Monitoring requirements
   - Performance benchmarks
   - Success criteria

7. **Risk Mitigation**
   - Identified risks and mitigation strategies
   - Contingency plans
   - Rollback procedures
   - Emergency response plan

8. **Timeline and Resources**
   - Migration timeline estimation
   - Resource requirements
   - Critical path analysis
   - Milestone definitions

Use the processor tools to analyze both source and target versions and provide a comprehensive, actionable migration plan with clear steps and success criteria.";
    }

    private string GetProcessorPerformanceAnalysisPrompt(Dictionary<string, object>? arguments)
    {
        var processorName = arguments?.GetValueOrDefault("processor_name")?.ToString();
        var versionRange = arguments?.GetValueOrDefault("version_range")?.ToString();
        var performanceMetrics = arguments?.GetValueOrDefault("performance_metrics")?.ToString();

        return $@"Please perform a comprehensive performance analysis for:
{(!string.IsNullOrEmpty(processorName) ? $"Processor Name: {processorName}" : "All processors")}
{(!string.IsNullOrEmpty(versionRange) ? $"Version Range: {versionRange}" : "")}
{(!string.IsNullOrEmpty(performanceMetrics) ? $"Focus Metrics: {performanceMetrics}" : "All performance metrics")}

Conduct the following performance analysis:

1. **Performance Baseline**
   - Current performance characteristics
   - Historical performance trends
   - Version-to-version performance comparison

2. **Throughput Analysis**
   - Processing capacity assessment
   - Peak throughput identification
   - Bottleneck analysis

3. **Latency Assessment**
   - Processing latency measurement
   - Response time analysis
   - Latency distribution patterns

4. **Resource Utilization**
   - CPU usage patterns
   - Memory consumption analysis
   - I/O performance characteristics

5. **Scalability Analysis**
   - Horizontal scaling capabilities
   - Vertical scaling requirements
   - Performance degradation patterns

6. **Performance Optimization**
   - Optimization opportunities identification
   - Performance tuning recommendations
   - Resource allocation suggestions

7. **Comparative Analysis**
   - Performance comparison across versions
   - Best performing configurations
   - Performance regression identification

8. **Monitoring Recommendations**
   - Key performance indicators (KPIs)
   - Monitoring strategy suggestions
   - Alert threshold recommendations

Use the processor tools to gather performance-related data and provide detailed performance insights with actionable optimization recommendations.";
    }

    private string GetProcessorTroubleshootingPrompt(Dictionary<string, object>? arguments)
    {
        var processorId = arguments?.GetValueOrDefault("processor_id")?.ToString();
        var errorDescription = arguments?.GetValueOrDefault("error_description")?.ToString();
        var troubleshootingScope = arguments?.GetValueOrDefault("troubleshooting_scope")?.ToString();

        return $@"Please troubleshoot the processor issue:
{(!string.IsNullOrEmpty(processorId) ? $"Processor ID: {processorId}" : "")}
{(!string.IsNullOrEmpty(errorDescription) ? $"Error Description: {errorDescription}" : "")}
{(!string.IsNullOrEmpty(troubleshootingScope) ? $"Troubleshooting Scope: {troubleshootingScope}" : "Full troubleshooting analysis")}

Perform comprehensive troubleshooting including:

1. **Issue Identification**
   - Problem symptom analysis
   - Error pattern identification
   - Root cause hypothesis

2. **Processor Health Check**
   - Implementation hash validation
   - Schema compatibility verification
   - Configuration validation

3. **Schema Analysis**
   - Input schema validation
   - Output schema verification
   - Schema version compatibility

4. **Implementation Validation**
   - Implementation integrity check
   - Version consistency validation
   - Dependency verification

5. **Runtime Analysis**
   - Execution environment assessment
   - Resource availability check
   - Performance bottleneck identification

6. **Error Diagnosis**
   - Error message analysis
   - Stack trace interpretation
   - Error frequency and patterns

7. **Resolution Strategies**
   - Immediate fix recommendations
   - Short-term workarounds
   - Long-term solution planning

8. **Prevention Measures**
   - Monitoring improvements
   - Validation enhancements
   - Best practice recommendations

Use the processor tools to gather diagnostic information and provide step-by-step troubleshooting guidance with clear resolution steps and prevention strategies.";
    }
}
