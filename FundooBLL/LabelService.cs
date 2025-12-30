using Business_Logic_Layer;
using Data_Access_Layer.Context;
using Model_Layer.Entities;
using Model_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;

public class LabelService : ILabelService
{
    private readonly FundooContext _context;

    public LabelService(FundooContext context)
    {
        _context = context;
    }

    public LabelResponseDTO Create(CreateLabelDTO dto, Guid userId)
    {
        var label = new Label
        {
            LabelId = Guid.NewGuid(),
            Name = dto.Name,
            UserId = userId
        };

        _context.Labels.Add(label);
        _context.SaveChanges();

        return new LabelResponseDTO
        {
            LabelId = label.LabelId,
            Name = label.Name
        };
    }

    public IEnumerable<LabelResponseDTO> GetAll(Guid userId)
    {
        return _context.Labels
            .Where(l => l.UserId == userId)
            .Select(l => new LabelResponseDTO
            {
                LabelId = l.LabelId,
                Name = l.Name
            })
            .ToList();
    }

    public bool Delete(Guid labelId, Guid userId)
    {
        var label = _context.Labels
            .FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);

        if (label == null)
            return false;

        _context.Labels.Remove(label);
        _context.SaveChanges();
        return true;
    }
}
