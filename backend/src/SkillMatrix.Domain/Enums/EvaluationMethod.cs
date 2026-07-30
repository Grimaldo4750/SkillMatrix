namespace SkillMatrix.Domain.Enums;

/// <summary>How a competency was assessed. The record evidences competence, not attendance.</summary>
public enum EvaluationMethod
{
    /// <summary>The evaluator observed the person performing the task.</summary>
    Observation = 1,

    /// <summary>The person passed a written or practical examination.</summary>
    Examination = 2,

    /// <summary>Competence was demonstrated during structured on-the-job training.</summary>
    OnTheJobTraining = 3,

    /// <summary>Competence follows from passing a course that grants the skill.</summary>
    CoursePass = 4,

    /// <summary>Competence is evidenced by a certification issued outside the company.</summary>
    ExternalCertification = 5,
}
