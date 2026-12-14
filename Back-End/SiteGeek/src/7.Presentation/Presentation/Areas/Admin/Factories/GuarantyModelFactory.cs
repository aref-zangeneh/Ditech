using Application.Guaranties;
using Application.Media.Interfaces;
using Domain.Entities.Guaranties;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Guaranties;
using SharedKernel.Extensions.Data;

namespace Presentation.Areas.Admin.Factories
{
    public partial class GuarantyModelFactory : IGuarantyModelFactory
    {
        #region Fields

        private readonly IGuarantyService _guarantyService;
        private readonly IPictureService _pictureService;

        #endregion

        #region Ctor

        public GuarantyModelFactory(IGuarantyService guarantyService, IPictureService pictureService)
        {
            _guarantyService = guarantyService;
            _pictureService = pictureService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare guaranty search model
        /// </summary>
        /// <param name="searchModel">guaranty search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty search model
        /// </returns>
        public virtual Task<GuarantySearchModel> PrepareGuarantySearchModelAsync(GuarantySearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged guaranty list model
        /// </summary>
        /// <param name="searchModel">guaranty search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty list model
        /// </returns>
        public virtual async Task<GuarantyListModel> PrepareParentGuarantyListModelAsync(GuarantySearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get guaranty
            var guaranties = (await _guarantyService.SearchGuarantiesAsync
                (name: searchModel.SearchGuarantyName)).ToPagedList(searchModel);

            //prepare grid model
            var model = await new GuarantyListModel().PrepareToGridAsync(searchModel, guaranties, () =>
             {
                 return guaranties.SelectAwait(async guaranty =>
                 {
                     //fill in model values from the entity
                     var guarantyModel = guaranty.ToModel<GuarantyModel>();
                     if (guaranty.LogoId != null)
                     {
                         guarantyModel.LogoUrl = await _pictureService.GetPictureUrlAsync(guaranty.LogoId.Value, 100);
                     }

                     return guarantyModel;
                 }).OrderBy(x => x.DisplayOrder);
             });

            return model;
        }

        /// <summary>
        /// Prepare paged guaranty list model
        /// </summary>
        /// <param name="searchModel">guaranty search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty list model
        /// </returns>
        public virtual async Task<GuarantyListModel> PrepareChildGuarantyListModelAsync(GuarantySearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get guaranty
            var childGuarantys = (await _guarantyService.GetChildGuarantiesByParentIdAsync(searchModel.ParentId)).ToPagedList(searchModel);

            //prepare grid model
            var model = await new GuarantyListModel().PrepareToGridAsync(searchModel, childGuarantys, () =>
             {
                 List<GuarantyModel> model = new List<GuarantyModel>();
                 return childGuarantys.SelectAwait(async guaranty =>
                 {
                     //fill in model values from the entity
                     var guarantyModel = guaranty.ToModel<GuarantyModel>();
                     if (guaranty.LogoId != null)
                     {
                         guarantyModel.LogoUrl = await _pictureService.GetPictureUrlAsync(guaranty.LogoId.Value, 100);
                     }

                     return guarantyModel;
                 }).OrderBy(x => x.DisplayOrder);
             });

            return model;
        }

        /// <summary>
        /// Prepare guaranty model
        /// </summary>
        /// <param name="model">guaranty model</param>
        /// <param name="guaranty">guaranty</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the guaranty model
        /// </returns>
        public virtual async Task<GuarantyModel> PrepareGuarantyModelAsync(GuarantyModel model,
            Guaranty guaranty)
        {
            //fill in model values from the entity
            if (guaranty != null)
            {
                model ??= guaranty.ToModel<GuarantyModel>();
                model.LogoId = guaranty.LogoId ?? 0;
                if (model.LogoId > 0)
                    model.LogoUrl = await _pictureService.GetPictureUrlAsync(model.LogoId, 100);
            }
            //set default values for the new model
            //if (guaranty == null)
            //    model.Port = 25;

            return model;
        }

        public virtual async Task<GuarantyModel> PrepareGuarantyModelAsync(Guaranty guaranty)
        {
            var model = guaranty.ToModel<GuarantyModel>();
            model.LogoId = guaranty.LogoId ?? 0;
            if (model.LogoId > 0)
                model.LogoUrl = await _pictureService.GetPictureUrlAsync(model.LogoId, 100);
            return model;
        }

        #endregion
    }
}
