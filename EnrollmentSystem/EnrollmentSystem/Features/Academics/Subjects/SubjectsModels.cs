using System.Collections.Generic;
using System.Data;
using System;

namespace EnrollmentSystem.Features.Academics.Subjects;

#region CreateSubject contracts

public sealed record CreateSubjectRequest(string Code, string Description, string Level);

public sealed record CreateSubjectResponse();

#endregion

#region DeleteSubject contracts

public sealed record DeleteSubjectRequest(string Id);

public sealed record DeleteSubjectResponse();

#endregion

#region GetSubjectDetails contracts

public sealed record GetSubjectDetailsRequest(string Id);

public sealed record GetSubjectDetailsResponse(DataTable Table);

#endregion

#region GetSubjects contracts

public sealed record GetSubjectsRequest(string Search);

public sealed record GetSubjectsResponse(DataTable Table);

#endregion

#region UpdateSubject contracts

public sealed record UpdateSubjectRequest(string Id, string Code, string Description, string Level);

public sealed record UpdateSubjectResponse();

#endregion
